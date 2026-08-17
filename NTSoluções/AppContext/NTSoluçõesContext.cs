using NTSoluções;
using NTSoluções.Forms;
using NTSoluções.Services;
using NTSoluções.Services.Api;
using NTSoluções.Services.Auth;
using NTSoluções.Session;


namespace NTSoluções.AplicationContext
{
    public class NTSolutionsContext : ApplicationContext, INavigationService
    {
        private LoginForm? _login;
        private MainForm? _main;
        /*
        private ConstructionForm? _construction;
        private ConstructionForm? _parentConstruction;
        private bool _suppressConstructionCloseHandler;
        private RegisterForm? _register;
        private ContractForm? _contract;
        */

        public NTSolutionsContext()
        {
            string savedToken = Properties.Settings.Default.AuthToken;

            ShowLogin(clearSession: string.IsNullOrWhiteSpace(savedToken));

            if (!string.IsNullOrWhiteSpace(savedToken))
            {
                ApiClient.SetBearerToken(savedToken);

                _login?.PrepareAutoLogin();
                _ = TryAutoLoginAsync();
            }
        }

        public void ShowLogin()
        {
            ShowLogin(clearSession: true);
        }

        private void ShowLogin(bool clearSession)
        {
            if (clearSession)
            {
                UserSession.Logout();
                AuthService.Logout();
            }

            //CloseConstruction();
            CloseMain();
            //CloseRegister();

            if (_login == null || _login.IsDisposed)
            {
                _login = new LoginForm();
                //_login.OnRegistration += ShowRegister;
                _login.OnLoginSuccess += ShowMain;
                _login.FormClosed += (_, _) => ExitThread();
            }

            _login.ResetForm();
            _login.Show();
            _login.BringToFront();
        }
        public void ShowMain()
        {
            CloseLogin();
            //CloseConstruction();

            if (_main == null || _main.IsDisposed)
            {
                _main = new MainForm();
                _main.OnLogout += ShowLogin;
                _main.FormClosed += (_, _) => ExitThread();
            }

            _main.Show();
            _main.BringToFront();
        }

        /*
        public void ShowRegister()
        {
            _login?.Hide();

            _register = new RegisterForm();
            _register.OnCancel += ShowLogin;
            _register.OnConclusion += ShowLogin;

            _register.FormClosed += (_, _) => _register = null;
            _register.Show();
        }

        public void OpenConstruction(ConstructionModel obra)
        {
            CloseLogin();

            _main?.Hide();

            bool openingSubConstruction = obra.ParentId != null;

            if (openingSubConstruction)
            {
                if (_construction != null && !_construction.IsDisposed)
                {
                    _parentConstruction = _construction;
                    _parentConstruction.Hide();
                }
            }
            else
            {
                CloseConstruction();
            }

            var form = new ConstructionForm(obra);

            _construction = form;

            form.OnClose += () => HandleConstructionClosed(form);

            form.FormClosed += (_, _) =>
            {
                if (ReferenceEquals(_construction, form))
                    _construction = null;
            };

            form.Show();
            form.BringToFront();
        }

        private void HandleConstructionClosed(ConstructionForm closedForm)
        {
            if (_suppressConstructionCloseHandler)
                return;

            bool closedFormWasSubConstruction =
                closedForm.Context.Construction.ParentId != null;

            if (closedFormWasSubConstruction &&
                _parentConstruction != null &&
                !_parentConstruction.IsDisposed)
            {
                _construction = _parentConstruction;
                _parentConstruction = null;

                _construction.Show();
                _construction.BringToFront();

                return;
            }

            _construction = null;
            _parentConstruction = null;

            ShowMain();
        }



        public void OpenContract(ContractDetails contract)
        {
            CloseLogin();

            _construction?.Hide();

            _contract = new ContractForm(contract);

            _contract.OnClose += async () =>
            {
                if (_construction == null || _construction.IsDisposed)
                    return;

                _construction.Show();
                _construction.BringToFront();

                await _construction.RefreshContractsAsync();
            };

            _contract.FormClosed += (_, _) => _contract = null;

            _contract.Show();
        }
        */
        private void CloseLogin()
        {
            if (_login != null && !_login.IsDisposed)
                _login.Hide();
        }

        private void CloseMain()
        {
            if (_main != null && !_main.IsDisposed)
                _main.Hide();
        }

        /*
        private void CloseRegister()
        {
            if (_register != null && !_register.IsDisposed)
            {
                _register.OnCancel -= ShowLogin;
                _register.OnConclusion -= ShowLogin;
                _register.Close();
                _register = null;
            }
        }

        private void CloseConstruction()
        {
            _suppressConstructionCloseHandler = true;

            try
            {
                if (_construction != null && !_construction.IsDisposed)
                    _construction.Close();

                if (_parentConstruction != null && !_parentConstruction.IsDisposed)
                    _parentConstruction.Close();

                _construction = null;
                _parentConstruction = null;
            }
            finally
            {
                _suppressConstructionCloseHandler = false;
            }
        }
        */
        private async Task TryAutoLoginAsync()
        {
            try
            {
                var user = await AuthService.GetCurrentUserAsync();

                if (user == null)
                {
                    UserSession.Logout();
                    AuthService.Logout();

                    await InvokeLoginFailureAsync(
                        "Sessão salva inválida ou expirada. Faça login novamente.");

                    return;
                }

                UserSession.Login(user);

                if (_login != null && !_login.IsDisposed)
                {
                    _login.BeginInvoke(new Action(() =>
                    {
                        ShowMain();
                    }));
                }
            }
            catch (HttpRequestException)
            {
                await InvokeLoginFailureAsync(
                    "Não foi possível conectar com a API do sistema.");
            }
            catch (Exception ex)
            {
                await InvokeLoginFailureAsync(
                    $"Erro ao restaurar sessão: {ex.Message}");
            }
        }

        private async Task InvokeLoginFailureAsync(string message)
        {
            UserSession.Logout();
            AuthService.Logout();

            if (_login == null || _login.IsDisposed)
                return;

            var tcs = new TaskCompletionSource<bool>();

            _login.BeginInvoke(new Action(async () =>
            {
                try
                {
                    await _login.ShowAutoLoginFailureAsync(message);
                    tcs.SetResult(true);
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            }));

            await tcs.Task;
        }
    }
}