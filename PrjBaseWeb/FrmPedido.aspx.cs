using PrjCalculadoraWeb.Classes;
using PrjFaturamento.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PrjCalculadoraWeb
{
    public partial class FrmPedido : System.Web.UI.Page
    {
        public Usuario usuario;
        protected void Page_Load(object sender, EventArgs e)
        {
            //usuario = (Usuario)Session["usuario"];

            usuario = new Usuario("Helio.Rangel",
                "32369280778",
                "helio.rangel", 'A');
            if(usuario == null)
            {
                Response.Redirect("LogIn.aspx", true);
                return;
            }
            if (comboCliente.Items.Count == 0)
            {

                List<Cliente> Lista = Cliente.Lista();
                List<String> nomes = new List<String>();
                List<String> indices = new List<String>();


                for (int i = 0; i < Lista.Count; i++)
                {
                    ListItem listItem = new ListItem();
                    nomes.Add(Lista[i].NomeFantasia);
                    indices.Add(Lista[i].Cnpj);
                }


                Util.MontaCombo(comboCliente, indices, nomes, "Selecione");
            }
            if (comboFornecedor.Items.Count == 0)
            {
                List<Fornecedor> fornecedores = Fornecedor.Lista();
                fornecedores.Sort();

                List<String> nomes = new List<String>();
                List<String> indices = new List<String>();

                for (int i = 0; i < fornecedores.Count; i++)
                {
                    nomes.Add(fornecedores[i].NomeFantasia);
                    indices.Add(fornecedores[i].Cnpj);
                }

                Util.MontaCombo(comboFornecedor, indices, nomes, "Selecione");
            }

            comboProduto.Items.Clear();

            if (comboFornecedor.SelectedValue != "0")
            {
                List<Produto> produtos = Produto.Lista();

                List<String> nomes = new List<String>();
                List<String> indices = new List<String>();

                for (int i = 0; i < produtos.Count; i++)
                {
                    if (produtos[i].fornecedor.Cnpj == comboFornecedor.SelectedValue)
                    {
                        nomes.Add(produtos[i].Nome);
                        indices.Add(produtos[i].Codigo);
                    }
                }

                Util.MontaCombo(comboProduto, indices, nomes, "Selecione");
            }

        }
    }
}