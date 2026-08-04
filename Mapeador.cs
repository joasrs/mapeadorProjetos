using MapeadorProjetos.Domain.Enum;
using MapeadorProjetos.Domain.Modelos;
using MapeadorProjetos.Infra;
using MapeadorProjetos.Properties;
using Mask;
using System.Diagnostics;

namespace MapeadorProjetos;

public class Mapeador : IDisposable
{
    private readonly Lazy<Random> _random = new();
    private ContextMenuStrip? contextMenu1;
    private NotifyIcon? notifyIcon1;
    private bool _abrirForm = true;
    private DadosDbDto? _dadosDb = null;

    public Mapeador()
    {
        _dadosDb = Repositorio.ObterDadosDb();
        _abrirForm = string.IsNullOrEmpty(_dadosDb?.DiretorioMapear) || !Path.Exists(_dadosDb.DiretorioMapear);
    }

    public bool Inicializar()
    {
        if (_abrirForm && !SelecionarEAtualizarDiretorio())
            return false;

        GerarNotifyIcon();

        return true;
    }

    private void AlterarDiretorio_Click(object? sender, EventArgs e)
    {
        if (SelecionarEAtualizarDiretorio())
            GerarNotifyIcon();
    }

    private bool SelecionarEAtualizarDiretorio()
    {
        if (_dadosDb == null) _dadosDb = new DadosDbDto();

        var frmSelecionarDiretorio = new frmSelecionarDiretorio(_dadosDb.DiretorioMapear ?? string.Empty);
        frmSelecionarDiretorio.ShowDialog();
        _dadosDb.DiretorioMapear = frmSelecionarDiretorio.DiretorioMapear;

        if (string.IsNullOrEmpty(_dadosDb.DiretorioMapear) || !Path.Exists(_dadosDb.DiretorioMapear))
            return false;

        Repositorio.SalvarDadosDb(_dadosDb);

        return true;
    }

    private void GerarNotifyIcon()
    {
        CarregarMapeadorProjetosIgnore();

        CarregarArquivosExtensoesProjeto();

        if (contextMenu1 == null) contextMenu1 = new ContextMenuStrip();
        contextMenu1.Items.Clear();

        GerarDiretoriosFavoritados(contextMenu1);

        ProcessarDiretorio(_dadosDb!.DiretorioMapear!, contextMenu1);

        if(contextMenu1.Items.Count == 0)
            contextMenu1.Items.Add(new ToolStripMenuItem("(Nenhum projeto encontrado)") { Enabled = false });

        contextMenu1.Items.Add(new ToolStripSeparator());

        GerarToolTipUteis(contextMenu1);

        contextMenu1.Items.Add(GerarToolStrip("Atualizar", Resources.update, onClick: (sender, e) => GerarNotifyIcon()));
        contextMenu1.Items.Add(GerarToolStrip("Alterar diretório", Resources.gear, onClick: AlterarDiretorio_Click));
        contextMenu1.Items.Add(GerarToolStrip("Fechar", Resources.x, (sender, e) => Application.Exit()));

        if (notifyIcon1 == null)
            notifyIcon1 = new NotifyIcon
            {
                Icon = Resources.hash4,
                Text = "Mapeador de projetos",
                Visible = true,
            };

        notifyIcon1.ContextMenuStrip = contextMenu1;
    }

    private void GerarDiretoriosFavoritados(ContextMenuStrip contextMenu)
    {
        if ((_dadosDb?.DiretoriosFavoritados?.Count ?? 0) == 0) return;

        foreach (var d in _dadosDb!.DiretoriosFavoritados!)
            contextMenu.Items.Add(GerarToolTipoSolucao(d.SolucaoDotNet, d.SolucaoVsCode, Resources.star, Resources.star));

        contextMenu.Items.Add(new ToolStripSeparator());
    }

    private void GerarToolTipUteis(ContextMenuStrip contextMenu)
    {
        var contextMenuTemp = new ContextMenuStrip();

        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CPF", Resources.gear, onClick: (sender, e) => GerarDocumento(true, false)));
        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CPF c/ máscara", Resources.gear, onClick: (sender, e) => GerarDocumento(true, true)));
        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CNPJ", Resources.gear, onClick: (sender, e) => GerarDocumento(false, false)));
        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CNPJ c/ máscara", Resources.gear, onClick: (sender, e) => GerarDocumento(false, true)));
        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CNPJ Alfanumérico", Resources.gear, onClick: (sender, e) => GerarCnpjAlfanumerico(false)));
        contextMenuTemp.Items.Add(GerarToolStrip("Gerar CNPJ Alfanumérico c/ máscara", Resources.gear, onClick: (sender, e) => GerarCnpjAlfanumerico(true)));

        var toolTipUteis = GerarToolStrip("Úteis", Resources.gear);

        toolTipUteis.DropDown = contextMenuTemp;
        contextMenu.Items.Add(toolTipUteis);
    }

    private void GerarDocumento(bool cpf, bool mascara)
    {
        var fncValidaResto = (int resto) => cpf ? (resto >= 10 ? 0 : resto) : (resto < 2 ? 0 : 11 - resto);
        var numeros = ( cpf ?
            _random.Value.Next(0, 99999999).ToString().Select(a => int.Parse(a.ToString())) :
            (_random.Value.Next(0, 99999999).ToString() + "0001").Select(a => int.Parse(a.ToString()))).ToList();

        var qtd0Left = cpf ? 9 : 12;
        if (numeros.Count < qtd0Left) numeros = (new int[qtd0Left - numeros.Count]).Select(a => 0).ToList().Concat(numeros).ToList();

        if (cpf)
        {
            numeros.Add(fncValidaResto(numeros.Select((c, idx) => c * (idx + 1)).Sum() % 11));
            numeros.Add(fncValidaResto(numeros.Select((c, idx) => c * idx).Sum() % 11));
        }
        else
        {
            var arrM1 = new int[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            numeros.Add(fncValidaResto(numeros.Select((c, idx) => c * arrM1[idx + 1]).Sum() % 11));
            numeros.Add(fncValidaResto(numeros.Select((c, idx) => c * arrM1[idx]).Sum() % 11));
        }

        var numeroStr = string.Join("", numeros);
        Clipboard.SetText(!mascara ? numeroStr : numeroStr.ToMasked(cpf ? "999.999.999-99" : "99.999.999/9999-99"));
    }

    private void GerarCnpjAlfanumerico(bool mascara)
    {
        var cnpjCalculo = new List<char>(12);
        for (int i = 0; i < 12; i++)
        {
            var n = _random.Value.Next(0, 36);
            var c = n < 10 ? (char)('0' + n) : (char)('A' + (n - 10));
            cnpjCalculo.Add(c);
        }

        Calcular(ref cnpjCalculo, [ 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 ]);
        Calcular(ref cnpjCalculo, [ 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 ]);

        var numeroStr = string.Join("", cnpjCalculo);
        Clipboard.SetText(!mascara ? numeroStr : numeroStr.ToMasked("99.999.999/9999-99"));

        void Calcular(ref List<char> cnpj, int[] multiplicador)
        {
            var resto = cnpj.Select((c, idx) => (c, idx)).Sum(cr => (((int)cr.c) - 48) * multiplicador[cr.idx]) % 11;
            cnpj.Add((char)((resto < 2 ? 0 : 11 - resto) + '0'));
        }
    }

    private void CarregarMapeadorProjetosIgnore()
    {
        if((_dadosDb?.ArquivosIgnorar?.Count ?? 0) > 0)
            return;

        _dadosDb?.ArquivosIgnorar = new List<string>
        {
            ".vs",
            ".git",
            ".sonarlint",
            "\\bin",
            "\\obj",
            "\\Properties",
            "\\node_modules",
            "\\ref",
            "\\packages",
        };

        Repositorio.SalvarDadosDb(_dadosDb!);
    }

    private void CarregarArquivosExtensoesProjeto()
    {
        if((_dadosDb?.ArquivosExtensoesProjetos?.Count ?? 0) > 0)
            return;

        string[] padroesDotNet = { "*.sln", "*.slnx" };
        string[] padroesVsCode = { ".env.development", "package.json" };

        _dadosDb?.ArquivosExtensoesProjetos = new List<ArquivosExtensoesProjeto>
        {
            new ArquivosExtensoesProjeto { TipoProjeto = TipoProjetoEnum.DotNet, ArquivosExtensoes = ["*.sln", "*.slnx"] },
            new ArquivosExtensoesProjeto { TipoProjeto = TipoProjetoEnum.VsCode, ArquivosExtensoes = [".env.development", "package.json"] },
        };

        Repositorio.SalvarDadosDb(_dadosDb!);
    }

    private ToolStripMenuItem GerarToolStrip(string texto, Image? imagem = null, EventHandler? onClick = null, ContextMenuStrip? contextMenuStripDropDown = null)
    {
        var toolStrip = new ToolStripMenuItem();
        if(contextMenuStripDropDown != null) toolStrip.DropDown = contextMenuStripDropDown;
        if(onClick != null) toolStrip.Click += onClick;
        if(imagem != null) toolStrip.Image = imagem;
        toolStrip.Text = texto;

        return toolStrip;
    }

    private void FavoritarDesfavoritarDiretorio(string? solucaoDotNet, string? solucaoVsCode, bool favoritar)
    {
        var diretorioFavoritado = ObterDiretorioFavoritado(solucaoDotNet, solucaoVsCode);

        if (favoritar && diretorioFavoritado == null)
        {
            if (_dadosDb?.DiretoriosFavoritados == null) 
                _dadosDb?.DiretoriosFavoritados = new();

            _dadosDb?.DiretoriosFavoritados?.Add(new DiretorioFavoritado
            {
                SolucaoDotNet = solucaoDotNet,
                SolucaoVsCode = solucaoVsCode
            });

            Repositorio.SalvarDadosDb(_dadosDb);
            GerarNotifyIcon();
            return;
        }

        if (!favoritar && diretorioFavoritado != null)
        {
            _dadosDb?.DiretoriosFavoritados?.Remove(diretorioFavoritado);
            
            Repositorio.SalvarDadosDb(_dadosDb);
            GerarNotifyIcon();
        }
    }

    private DiretorioFavoritado? ObterDiretorioFavoritado(string? solucaoDotNet, string? solucaoVsCode)
    {
        return _dadosDb?.DiretoriosFavoritados?.FirstOrDefault(d =>
            (!string.IsNullOrWhiteSpace(d.SolucaoDotNet) && d.SolucaoDotNet == solucaoDotNet) ||
            !string.IsNullOrWhiteSpace(d.SolucaoVsCode) && d.SolucaoVsCode == solucaoVsCode
        );
    }

    private void GerarToolTipFavoritos(ContextMenuStrip contextMenuTemp, string? solucaoDotNet, string? solucaoVsCode)
    {
        var diretorioFavoritado = ObterDiretorioFavoritado(solucaoDotNet, solucaoVsCode);

        if(diretorioFavoritado == null)
            contextMenuTemp.Items.Add(GerarToolStrip("Favoritar", Resources.star, onClick: (sender, e) => FavoritarDesfavoritarDiretorio(solucaoDotNet, solucaoVsCode, true)));
        else
            contextMenuTemp.Items.Add(GerarToolStrip("Desfavoritar", Resources.estrela_off1, onClick: (sender, e) => FavoritarDesfavoritarDiretorio(solucaoDotNet, solucaoVsCode, false)));
    }

    private ToolStripMenuItem GerarToolTipoSolucao(string? solucaoDotNet, string? solucaoVsCode, Bitmap iconSolucaoDotNet, Bitmap iconSolucaoVsCode)
    {
        ToolStripMenuItem? item = null;

        var contextMenuTemp = new ContextMenuStrip();

        GerarToolTipFavoritos(contextMenuTemp, solucaoDotNet, solucaoVsCode);

        contextMenuTemp.Items.Add(new ToolStripSeparator());

        var solucaoAbriLocalDoArquivo = !string.IsNullOrWhiteSpace(solucaoDotNet) ? solucaoDotNet : solucaoVsCode;
        contextMenuTemp.Items.Add(GerarToolStrip("Abrir local do arquivo", Resources.folder6, onClick: (sender, e) => Process.Start("explorer.exe", $"/select,\"{solucaoAbriLocalDoArquivo}\"")));

        if (File.Exists(solucaoDotNet))
        {
            contextMenuTemp.Items.Add(GerarToolStrip("Abrir com...", onClick: (sender, e) => Process.Start("rundll32.exe", $"shell32.dll,OpenAs_RunDLL {solucaoDotNet}")));
            item = GerarToolStrip(Path.GetFileNameWithoutExtension(solucaoDotNet), iconSolucaoDotNet, (sender, e) => Process.Start(new ProcessStartInfo(solucaoDotNet) { UseShellExecute = true }));
        }
        else
        {
            var parent = Directory.GetParent(solucaoVsCode!);
            item = GerarToolStrip(parent!.Name, iconSolucaoVsCode, (sender, e) => Process.Start(new ProcessStartInfo("code") { Arguments = $"\"{parent.FullName}\"", UseShellExecute = true }));
        }

        item.DropDown = contextMenuTemp;

        return item;
    }

    private ContextMenuStrip? ProcessarDiretorio(string path, ContextMenuStrip? contextMenu = null)
    {
        var padroesDotNet = _dadosDb!.ArquivosExtensoesProjetos!.Where(p => p.TipoProjeto == TipoProjetoEnum.DotNet).SelectMany(p => p.ArquivosExtensoes!).ToArray();
        var padroesVsCode = _dadosDb!.ArquivosExtensoesProjetos!.Where(p => p.TipoProjeto == TipoProjetoEnum.VsCode).SelectMany(p => p.ArquivosExtensoes!).ToArray();

        foreach (var d in Directory.GetDirectories(path))
        {
            if (_dadosDb!.ArquivosIgnorar!.Any(d.EndsWith))
                continue;

            ToolStripMenuItem? item = null;

            var solucao = padroesDotNet
                .SelectMany(p => Directory.EnumerateFiles(d, p, SearchOption.TopDirectoryOnly))
                .FirstOrDefault() ?? string.Empty;

            var solucaoVsCode = padroesVsCode
                .SelectMany(p => Directory.EnumerateFiles(d, p, SearchOption.TopDirectoryOnly))
                .FirstOrDefault() ?? string.Empty;

            if (File.Exists(solucao) || File.Exists(solucaoVsCode))
            {
                item = GerarToolTipoSolucao(solucao, solucaoVsCode, Resources.dotnet_img, Resources.vscode);
            }
            else
            {
                var c = ProcessarDiretorio(d);
                if (c != null) item = GerarToolStrip(Path.GetFileName(d), Resources.folder6, contextMenuStripDropDown: c);
            }

            if (item != null)
            {
                if (contextMenu == null) contextMenu = new ContextMenuStrip();
                contextMenu.Items.Add(item);
            }
        }

        return contextMenu;
    }

    public void Dispose()
    {
        contextMenu1?.Dispose();
        notifyIcon1?.Dispose();
    }
}
