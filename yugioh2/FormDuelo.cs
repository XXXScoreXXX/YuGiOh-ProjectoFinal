using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace yugioh2
{
    public partial class FormDuelo : Form
    {
        private List<Carta> mazoJugador;

        // ✔ Constructor que recibe el mazo
        public FormDuelo(List<Carta> mazoJugador)
        {
            InitializeComponent();
            this.mazoJugador = mazoJugador;

            // Aquí puedes usar el mazo como quieras
            // Ejemplo: mostrar las cartas del jugador en el duelo
        }
    }
}

