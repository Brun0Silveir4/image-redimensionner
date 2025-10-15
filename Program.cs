using System.Drawing;

namespace redimensionador
{

    class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Iniciando redimencionador");

            Thread thread = new Thread(Redimencionar);

            thread.Start();



            Console.Read();
        }

        static void Redimencionar()
        {
            #region "Diretorios"
            string diretorio_entrada = "Arquivos_Entrada";
            string diretorio_finalizados = "Arquivos_Finalizados";
            string diretorio_redimensionados = "Arquivos_Redimensionados";

            if (!Directory.Exists(diretorio_entrada))
            {
                Directory.CreateDirectory(diretorio_entrada);
            }

            if (!Directory.Exists(diretorio_finalizados))
            {
                Directory.CreateDirectory(diretorio_finalizados);
            }

            if (!Directory.Exists(diretorio_redimensionados))
            {
                Directory.CreateDirectory(diretorio_redimensionados);
            }
            #endregion

            while (true)
            {
                // Programa vai usar para a pasta de entrada
                // caso tenha arquivo, irá redimensionar
                var arquivosEntrada = Directory.EnumerateFiles(diretorio_entrada);

                // ler o tamanho que irá redimensionar
                int tamanho = 200;

                foreach (var oneFile in arquivosEntrada)
                {
                    FileStream fileStream = new FileStream(oneFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                    FileInfo fileInfo = new FileInfo(oneFile);

                    // Redimensiona

                    // copia os arquivos redimensionados para a pasta de redimensionados

                    // move o arquivo de entrada para a pasta de finalizados
                }
                Thread.Sleep(new TimeSpan(0, 0, 2));
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="imagem">Imagem a ser redimensionada</param>
        /// <param name="altura">Altura que desejamos redimensionar</param>
        /// <param name="caminho">Caminho aonde iremos gravar o arquivo redimensionado</param>
        /// <returns></returns>
        static void Redimensionador(Image imagem, int altura, string caminho)
        {
            double ratio = (double)altura / imagem.Height;
            int newWidth = (int)(imagem.Width * ratio);
            int newHeight = (int)(imagem.Height * ratio);

            Bitmap newImage = new Bitmap(newWidth, newHeight);

            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.DrawImage(imagem, 0, 0, newWidth, newHeight);
            }
            newImage.Save(caminho);
            imagem.Dispose();
        }
    }
}
