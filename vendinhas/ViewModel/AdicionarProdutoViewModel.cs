
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using Vendinhas.Data;
using Vendinhas.Model;
using Vendinhas.Views;
using Vendinhas.Views.ProdutosPageFolder;

namespace Vendinhas.ViewModel
{
    public partial class AdicionarProdutoViewModel:ObservableObject
    {
        private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        DateTime dataReggistroProduto = DateTime.Now;
        [ObservableProperty]
        string nome;

        [ObservableProperty]
        string infoLucro;

        [ObservableProperty]
        string infoLucroColor;

        [ObservableProperty]
        string choosedImagePath;

        [ObservableProperty]
        ImageSource? sourceImage = "picture.png";

        FileResult? fileResult;
        
        // Constante para o nome da subpasta
        private const string SubPastaImagens = "ImagensSaved";

        public AdicionarProdutoViewModel(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;
        }


        [RelayCommand]
        async Task OpenChooseImage()
        {
            var OptionsImage = new PickOptions()
            {
                PickerTitle = "Selecione Uma Imagem do produto",
                FileTypes = FilePickerFileType.Images
            };

            // 1. SELECIONAR ARQUIVO
            // Lembre-se de verificar o resultado ANTES de tentar acessá-lo!
            fileResult = await FilePicker.Default.PickAsync(OptionsImage);

            if (fileResult == null)
                return;

            // 2. PREPARAR CAMINHOS

            string pastaBase = FileSystem.AppDataDirectory; // O caminho base do armazenamento privado
            string pastaDestino = Path.Combine(pastaBase, SubPastaImagens);

            // O nome do arquivo será o nome original do arquivo selecionado
            string nomeArquivo = fileResult.FileName;

            // O caminho completo do NOVO arquivo, dentro da pasta de destino
            ChoosedImagePath = Path.Combine(pastaDestino, nomeArquivo);

            // 3. GARANTIR O DIRETÓRIO (CORREÇÃO DO ERRO)
            // Cria a subpasta "ImagensSaved" se ela não existir.
            Directory.CreateDirectory(pastaDestino);
            SourceImage = fileResult.FullPath;


        }

        // 🌟 Usar Task para operações assíncronas de I/O
        async Task SaveImageAsync()
        {
            if (fileResult == null || string.IsNullOrEmpty(ChoosedImagePath))
                return;

            try
            {
                // Usar 'using' garante que os streams são fechados e liberados corretamente
                // Abrir o stream de leitura do arquivo original
                using (var streamEntrada = await fileResult.OpenReadAsync())
                // Abrir o stream de escrita no novo caminho de destino
                using (var streamSaida = File.Create(ChoosedImagePath))
                {
                    // Copiar de forma assíncrona é mais eficiente e evita travar a UI
                    await streamEntrada.CopyToAsync(streamSaida);
                }

                // Opcional: Notificação de sucesso
                await Shell.Current.DisplayAlert("Sucesso", $"Imagem salva em: {ChoosedImagePath}", "OK");
            }
            catch (Exception ex)
            {
                // Tratar qualquer erro de I/O ou permissão
                await Shell.Current.DisplayAlert("Erro", $"Não foi possível salvar a imagem: {ex.Message}", "OK");
            }
        }


        [RelayCommand]
        async Task SaveAndGoBack()
        {
            if (string.IsNullOrWhiteSpace(Nome))
            {
                await Shell.Current.DisplayAlert("Nome do produto", "Informe o nome do produto e tente novamente!", "Ok");
                return;
            }
            try
            {
                var produtoExist = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(p => p.Name.ToLower() == Nome.ToLower());
                if (produtoExist != null)
                {
                    await Shell.Current.DisplayAlert($"Produto {Nome} já existe.", "", "Ok");
                    return;
                }

                await _produtosContext.ProdutosDb.AddAsync(new Produtos
                {
                    Name = Nome.Trim(),
                    Foto = ChoosedImagePath,
                    DataRegistro = DataReggistroProduto
                });
                await _produtosContext.SaveChangesAsync();
                await SaveImageAsync();

                await Shell.Current.GoToAsync("..");

            }
            catch (Exception error)
            {
                string mensagemErroDetalhada = error.Message;

                // Tenta buscar a exceção interna (que contém o erro SQLite)
                if (error.InnerException != null)
                {
                    mensagemErroDetalhada = error.InnerException.Message;
                }
                await Shell.Current.DisplayAlert("Erro de Cadastro", $"Não foi Possível Cadastrar o produto. Erro: {mensagemErroDetalhada}", "Ok");
            }


        }
    }

}
