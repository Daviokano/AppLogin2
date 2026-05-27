using AppLogin.Models;

namespace AppLogin.Libraries.Login
{
    public class LoginColaborador
    {
        private string Key = "Login.Colaborador";
        private Sessao.Sessao _sessao;

        public LoginSessao(Sessao sessao)
        {
            _sessao = sessao;
        }

        public void Login(Colaborador colaborador)
        {
            // Serializar
            string colaboradorJSONString = JsonConvert.SerializeObject(cliente);

            _sessao.Cadastrar(Key, colaboradorJSONString);
        }

        public Cliente GetColaborador()
        {
            // Deserializar
            if (_sessao.Existe(Key))
            {
                string colaboradorJSONString = _sessao.Consultar(Key);
                return JsonConvert.DeserializeObject<Colaborador>(colaboradorJSONString);
            }
            else
            {
                return null;
            }
        }

        public void Logout()
        {
            _sessao.RemoverTodos();
        }
    }
}
