using System;
using NUnit.Framework;
using UltimaFuncion.Nucleo;

namespace UltimaFuncion.Pruebas
{
    public sealed class PruebasVitalidad
    {
        [Test]
        public void EmpiezaConLaVidaCompleta()
        {
            var vida = new Vitalidad(100f);
            Assert.That(vida.Actual, Is.EqualTo(100f));
            Assert.That(vida.Fraccion, Is.EqualTo(1f));
            Assert.That(vida.EstaVivo, Is.True);
        }

        [Test]
        public void ElDanioRestaVida()
        {
            var vida = new Vitalidad(100f);
            Assert.That(vida.RecibirDanio(30f), Is.EqualTo(30f));
            Assert.That(vida.Actual, Is.EqualTo(70f));
        }

        [Test]
        public void ElDanioDeMasNoBajaDeCero()
        {
            var vida = new Vitalidad(50f);
            Assert.That(vida.RecibirDanio(80f), Is.EqualTo(50f));
            Assert.That(vida.Actual, Is.EqualTo(0f));
            Assert.That(vida.EstaVivo, Is.False);
        }

        [Test]
        public void SeAgotaUnaSolaVez()
        {
            var vida = new Vitalidad(20f);
            int avisos = 0;
            vida.Agotada += _ => avisos++;

            vida.RecibirDanio(20f);
            Assert.That(vida.RecibirDanio(20f), Is.EqualTo(0f));

            Assert.That(avisos, Is.EqualTo(1));
        }

        [TestCase(0f)]
        [TestCase(-10f)]
        [TestCase(float.NaN)]
        public void ElDanioInvalidoNoHaceNada(float cantidad)
        {
            var vida = new Vitalidad(100f);
            int cambios = 0;
            vida.Cambio += _ => cambios++;

            Assert.That(vida.RecibirDanio(cantidad), Is.EqualTo(0f));
            Assert.That(vida.Actual, Is.EqualTo(100f));
            Assert.That(cambios, Is.EqualTo(0));
        }

        [Test]
        public void RestaurarDevuelveTodaLaVida()
        {
            var vida = new Vitalidad(100f);
            vida.RecibirDanio(100f);
            vida.Restaurar();
            Assert.That(vida.Actual, Is.EqualTo(100f));
            Assert.That(vida.EstaVivo, Is.True);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        public void NoAceptaVidaMaximaInvalida(float maxima)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new Vitalidad(maxima));
        }
    }
}
