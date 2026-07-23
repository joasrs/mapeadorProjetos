namespace MapeadorProjetos;

public partial class frmSelecionarDiretorio : Form
{
    public string DiretorioMapear => _diretorioMapear;
    private string _diretorioMapear = string.Empty;

    public frmSelecionarDiretorio(string diretorioPadrao)
    {
        InitializeComponent();
        _diretorioMapear = diretorioPadrao;
        txtDiretorioSelecionado.Text = _diretorioMapear;
    }

    private void btnSelecionarDiretorio_Click(object sender, EventArgs e)
    {
        var folderBrowserDialog = new FolderBrowserDialog();
        folderBrowserDialog.ShowDialog();
        _diretorioMapear = folderBrowserDialog.SelectedPath;
        txtDiretorioSelecionado.Text = _diretorioMapear;
    }

    private void btnConfirmar_Click(object sender, EventArgs e)
    {
        if (Path.Exists(_diretorioMapear))
            this.Close();
        else
            MessageBox.Show("Diretório selecionado não é válido.");
    }
}
