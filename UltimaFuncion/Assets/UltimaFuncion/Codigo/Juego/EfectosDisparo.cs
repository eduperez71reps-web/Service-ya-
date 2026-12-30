using System.Collections.Generic;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>
    /// Dibuja los clavos volando y los chispazos de todos los personajes, siempre con objetos reutilizados.
    /// Es solo visual: el daño ya lo calculó <see cref="TiradorPersonaje"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EfectosDisparo : MonoBehaviour
    {
        private const float SegundosChispazo = 0.18f;
        private const float TamanioImpacto = 0.35f;
        private const float TamanioFogonazo = 0.22f;

        [SerializeField] private GameObject prefabTrazadora;
        [SerializeField] private GameObject prefabChispazo;
        [SerializeField, Min(1f)] private float velocidadTrazadora = 140f;
        [SerializeField, Min(1)] private int cantidadInicial = 16;
        [SerializeField, Tooltip("Personajes que ya están en la escena al empezar.")]
        private TiradorPersonaje[] tiradoresIniciales = new TiradorPersonaje[0];

        private readonly List<Trazadora> _trazadoras = new List<Trazadora>(32);
        private readonly List<Chispazo> _chispazos = new List<Chispazo>(32);
        private readonly List<TiradorPersonaje> _tiradores = new List<TiradorPersonaje>(16);
        private PiscinaDeObjetos _piscinaTrazadoras;
        private PiscinaDeObjetos _piscinaChispazos;

        private struct Trazadora
        {
            public Transform Objeto;
            public Vector3 Desde;
            public Vector3 Hasta;
            public float Edad;
            public float Duracion;
            public bool Choca;
        }

        private struct Chispazo
        {
            public Transform Objeto;
            public float Edad;
            public float Tamanio;
        }

        private void Awake()
        {
            _piscinaTrazadoras = new PiscinaDeObjetos(prefabTrazadora, transform, cantidadInicial);
            _piscinaChispazos = new PiscinaDeObjetos(prefabChispazo, transform, cantidadInicial);

            foreach (TiradorPersonaje tirador in tiradoresIniciales)
            {
                Registrar(tirador);
            }
        }

        private void OnDestroy()
        {
            foreach (TiradorPersonaje tirador in _tiradores)
            {
                if (tirador != null)
                {
                    tirador.Disparo -= AlDisparar;
                }
            }
        }

        /// <summary>Empieza a mostrar los tiros de un personaje.</summary>
        public void Registrar(TiradorPersonaje tirador)
        {
            if (tirador == null || _tiradores.Contains(tirador))
            {
                return;
            }

            _tiradores.Add(tirador);
            tirador.Disparo += AlDisparar;
        }

        private void Update()
        {
            float segundos = Time.deltaTime;
            ActualizarTrazadoras(segundos);
            ActualizarChispazos(segundos);
        }

        private void AlDisparar(InfoDisparo info)
        {
            Vector3 recorrido = info.Destino - info.Boca;
            float distancia = recorrido.magnitude;
            Quaternion rotacion = distancia > 0.01f ? Quaternion.LookRotation(recorrido) : Quaternion.identity;

            _trazadoras.Add(new Trazadora
            {
                Objeto = _piscinaTrazadoras.Tomar(info.Boca, rotacion),
                Desde = info.Boca,
                Hasta = info.Destino,
                Duracion = Mathf.Max(0.02f, distancia / velocidadTrazadora),
                Choca = info.ChocoConAlgo
            });

            CrearChispazo(info.Boca, TamanioFogonazo);
        }

        private void CrearChispazo(Vector3 posicion, float tamanio)
        {
            Transform objeto = _piscinaChispazos.Tomar(posicion, Random.rotationUniform);
            objeto.localScale = Vector3.one * tamanio;
            _chispazos.Add(new Chispazo { Objeto = objeto, Tamanio = tamanio });
        }

        private void ActualizarTrazadoras(float segundos)
        {
            for (int i = _trazadoras.Count - 1; i >= 0; i--)
            {
                Trazadora trazadora = _trazadoras[i];
                trazadora.Edad += segundos;

                if (trazadora.Edad >= trazadora.Duracion)
                {
                    _piscinaTrazadoras.Devolver(trazadora.Objeto);
                    QuitarRapido(_trazadoras, i);
                    if (trazadora.Choca)
                    {
                        CrearChispazo(trazadora.Hasta, TamanioImpacto);
                    }

                    continue;
                }

                trazadora.Objeto.position =
                    Vector3.Lerp(trazadora.Desde, trazadora.Hasta, trazadora.Edad / trazadora.Duracion);
                _trazadoras[i] = trazadora;
            }
        }

        private void ActualizarChispazos(float segundos)
        {
            for (int i = _chispazos.Count - 1; i >= 0; i--)
            {
                Chispazo chispazo = _chispazos[i];
                chispazo.Edad += segundos;

                if (chispazo.Edad >= SegundosChispazo)
                {
                    _piscinaChispazos.Devolver(chispazo.Objeto);
                    QuitarRapido(_chispazos, i);
                    continue;
                }

                float resto = 1f - chispazo.Edad / SegundosChispazo;
                chispazo.Objeto.localScale = Vector3.one * (chispazo.Tamanio * resto);
                _chispazos[i] = chispazo;
            }
        }

        private static void QuitarRapido<T>(List<T> lista, int indice)
        {
            int ultimo = lista.Count - 1;
            lista[indice] = lista[ultimo];
            lista.RemoveAt(ultimo);
        }
    }
}
