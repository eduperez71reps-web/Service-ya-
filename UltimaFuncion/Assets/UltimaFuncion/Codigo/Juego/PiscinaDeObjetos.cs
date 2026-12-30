using System.Collections.Generic;
using UnityEngine;

namespace UltimaFuncion.Juego
{
    /// <summary>
    /// Guarda copias de un prefab para reutilizarlas (object pooling).
    /// Evita crear y destruir objetos durante la partida, que en celulares produce tirones.
    /// </summary>
    public sealed class PiscinaDeObjetos
    {
        private readonly GameObject _prefab;
        private readonly Transform _padre;
        private readonly Stack<Transform> _libres;

        public PiscinaDeObjetos(GameObject prefab, Transform padre, int cantidadInicial)
        {
            _prefab = prefab;
            _padre = padre;
            _libres = new Stack<Transform>(cantidadInicial);

            for (int i = 0; i < cantidadInicial; i++)
            {
                _libres.Push(Crear());
            }
        }

        public Transform Tomar(Vector3 posicion, Quaternion rotacion)
        {
            Transform objeto = _libres.Count > 0 ? _libres.Pop() : Crear();
            objeto.SetPositionAndRotation(posicion, rotacion);
            objeto.gameObject.SetActive(true);
            return objeto;
        }

        public void Devolver(Transform objeto)
        {
            objeto.gameObject.SetActive(false);
            _libres.Push(objeto);
        }

        private Transform Crear()
        {
            GameObject copia = Object.Instantiate(_prefab, _padre);
            copia.SetActive(false);
            return copia.transform;
        }
    }
}
