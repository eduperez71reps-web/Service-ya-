using System;
using NUnit.Framework;
using UltimaFuncion.Nucleo;

namespace UltimaFuncion.Pruebas
{
    public sealed class PruebasEstadoArma
    {
        private static EstadoArma CrearArma(int cargador = 12, int reserva = 60, float porSegundo = 4f, float recarga = 1.4f) =>
            new EstadoArma(new ParametrosArma(cargador, reserva, porSegundo, recarga));

        private static void Vaciar(EstadoArma arma)
        {
            while (!arma.CargadorVacio)
            {
                arma.IntentarDisparar();
                arma.Avanzar(1f);
            }
        }

        [Test]
        public void DispararGastaUnaMunicion()
        {
            EstadoArma arma = CrearArma();
            Assert.That(arma.IntentarDisparar(), Is.True);
            Assert.That(arma.EnCargador, Is.EqualTo(11));
            Assert.That(arma.EnReserva, Is.EqualTo(60));
        }

        [Test]
        public void NoDisparaAntesDeTiempo()
        {
            EstadoArma arma = CrearArma(porSegundo: 4f);
            arma.IntentarDisparar();
            arma.Avanzar(0.1f);
            Assert.That(arma.IntentarDisparar(), Is.False);
            arma.Avanzar(0.16f);
            Assert.That(arma.IntentarDisparar(), Is.True);
        }

        [TestCase(20)]
        [TestCase(30)]
        [TestCase(60)]
        [TestCase(144)]
        public void LaCadenciaEsLaMismaACualquierFps(int fps)
        {
            EstadoArma arma = CrearArma(cargador: 1000, porSegundo: 7f);
            int tiros = 0;
            for (int cuadro = 0; cuadro < fps * 10; cuadro++)
            {
                arma.Avanzar(1f / fps);
                if (arma.IntentarDisparar())
                {
                    tiros++;
                }
            }

            Assert.That(tiros, Is.InRange(69, 71));
        }

        [Test]
        public void EsperarSinDispararNoAcumulaTiros()
        {
            EstadoArma arma = CrearArma(porSegundo: 4f);
            arma.Avanzar(5f);
            arma.Avanzar(5f);
            Assert.That(arma.IntentarDisparar(), Is.True);
            Assert.That(arma.IntentarDisparar(), Is.False);
            arma.Avanzar(0.2f);
            Assert.That(arma.IntentarDisparar(), Is.False);
        }

        [Test]
        public void RecargarPasaMunicionDeLaReserva()
        {
            EstadoArma arma = CrearArma();
            arma.IntentarDisparar();
            arma.Avanzar(1f);
            arma.IntentarDisparar();

            Assert.That(arma.IntentarRecargar(), Is.True);
            arma.Avanzar(0.7f);
            Assert.That(arma.Recargando, Is.True);
            Assert.That(arma.ProgresoRecarga, Is.EqualTo(0.5f).Within(0.001f));
            Assert.That(arma.EnCargador, Is.EqualTo(10));

            arma.Avanzar(0.71f);
            Assert.That(arma.Recargando, Is.False);
            Assert.That(arma.EnCargador, Is.EqualTo(12));
            Assert.That(arma.EnReserva, Is.EqualTo(58));
        }

        [Test]
        public void NoDisparaMientrasRecarga()
        {
            EstadoArma arma = CrearArma();
            arma.IntentarDisparar();
            arma.IntentarRecargar();
            arma.Avanzar(1f);
            Assert.That(arma.IntentarDisparar(), Is.False);
        }

        [Test]
        public void ConPocaReservaCargaLoQueQueda()
        {
            EstadoArma arma = CrearArma(cargador: 12, reserva: 5);
            Vaciar(arma);
            Assert.That(arma.IntentarDisparar(), Is.False);

            Assert.That(arma.IntentarRecargar(), Is.True);
            arma.Avanzar(2f);
            Assert.That(arma.EnCargador, Is.EqualTo(5));
            Assert.That(arma.EnReserva, Is.EqualTo(0));

            Vaciar(arma);
            Assert.That(arma.IntentarRecargar(), Is.False);
        }

        [Test]
        public void NoRecargaConElCargadorLleno()
        {
            Assert.That(CrearArma().IntentarRecargar(), Is.False);
        }

        [Test]
        public void VolverAPedirRecargaNoLaReinicia()
        {
            EstadoArma arma = CrearArma();
            arma.IntentarDisparar();
            arma.IntentarRecargar();
            arma.Avanzar(1f);
            Assert.That(arma.IntentarRecargar(), Is.False);
            arma.Avanzar(0.5f);
            Assert.That(arma.CargadorLleno, Is.True);
        }

        [Test]
        public void NoAceptaValoresImposibles()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new ParametrosArma(0, 10, 4f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ParametrosArma(10, -1, 4f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ParametrosArma(10, 10, 0f, 1f));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ParametrosArma(10, 10, 4f, -1f));
        }
    }
}
