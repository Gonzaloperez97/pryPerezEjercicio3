using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pryPerezEjercicio3
{
    internal class Repuesto
    {
        // Esto es un atajo de C# para crear una variable pública.
        // { get; set; } significa: "permite que otros lean (get) y escriban (set) este valor".

        public string Marca { get; set; }
        public string Origen { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public float Precio { get; set; }
    }
}
