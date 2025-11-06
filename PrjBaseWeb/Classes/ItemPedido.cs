using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace PrjCalculadoraWeb.Classes
{
    [Serializable]
    public class ItemPedido : IComparable<ItemPedido>
    {
        private static int contador = 0;

        public ItemPedido(Produto produto, int quantidade)
        {
            Produto = produto;
            Quantidade = quantidade;
            Codigo = (++contador).ToString("D6") ;
        }

        public String Codigo { get; private set; }
        public Produto Produto { get; set; }
        public int Quantidade { get; set; }

        int IComparable<ItemPedido>.CompareTo(ItemPedido other)
        {
            return Codigo.CompareTo(other.Codigo);
        }
    }
}