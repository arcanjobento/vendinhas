using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using Vendinhas.Data;

namespace Vendinhas.ViewModel
{
    [QueryProperty(nameof(IdProduto), "id")]
    public partial class EditarProdutosViewModel:ObservableObject
    {
        [ObservableProperty]
        int idProduto; private readonly ProdutosContext _produtosContext;

        [ObservableProperty]
        DateTime dataReggistroProduto = DateTime.Now;
        [ObservableProperty]
        string nome;

        [ObservableProperty]
        string choosedImagePath;

        [ObservableProperty]
        string sourceImage = "picture.png";

        FileResult? fileResult;

        // Constante para o nome da subpasta
        private const string SubPastaImagens = "ImagensSaved";

        public EditarProdutosViewModel(ProdutosContext produtosContext)
        {
            _produtosContext = produtosContext;
        }

        partial void OnIdProdutoChanged(int oldValue, int newValue)
        {
            if(newValue > 0)
            {
                CarregarProduto(newValue);
            }
        }
        public async void CarregarProduto(int newValue)
        {
            var produtoResult = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(p=>p.Id == newValue);
            if(produtoResult is null)
            {
                await Shell.Current.DisplayAlert("Produto não encontrado", "", "Ok");
                await Shell.Current.GoToAsync("..");
                return;

            }

            DataReggistroProduto = produtoResult.DataRegistro;
            Nome = produtoResult.Name;
            SourceImage = produtoResult.Foto;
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

            
            string pastaBase = FileSystem.AppDataDirectory; 
            
            // O caminho base do armazenamento privado

            string pastaDestino = Path.Combine(pastaBase, SubPastaImagens);
            string nomeArquivo = fileResult.FileName;
            ChoosedImagePath = Path.Combine(pastaDestino, nomeArquivo);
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
                using (var streamEntrada = await fileResult.OpenReadAsync())

                using (var streamSaida = File.Create(ChoosedImagePath))
                {
                    await streamEntrada.CopyToAsync(streamSaida);
                }

                await Shell.Current.DisplayAlert("Sucesso", $"Imagem salva em: {ChoosedImagePath}", "OK");

            }
            catch (Exception ex)
            {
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

                var image = ChoosedImagePath;
                if (string.IsNullOrWhiteSpace(ChoosedImagePath) || ChoosedImagePath == null)
                {
                    image = SourceImage;
                }
                    var produtoResult = await _produtosContext.ProdutosDb.FirstOrDefaultAsync(p => p.Id == IdProduto);
                produtoResult.Name = Nome.Trim();
                produtoResult.Foto = image;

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
