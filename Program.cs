using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Core;
using Azure.Identity;
using Azure.Storage.Blobs;

class Program
{
    static async Task Main(string[] args)
    {
        // 1. URI del Blob en el Azure Storage Account
        string blobUri = "https://swtstgrgcdevwe012.blob.core.windows.net/rgc/SQLQuery4.sql";

        // 2. Crear un cliente para el blob utilizando DefaultAzureCredential
        var credential = new DefaultAzureCredential();        
        var blobClient = new BlobClient(new Uri(blobUri), credential);

        try
        {
            Console.WriteLine("Obteniendo token desde Entra ID...");
            var token = await credential.GetTokenAsync(new TokenRequestContext(new[] { "https://storage.azure.com/" }));
            Console.WriteLine("Token obtenido correctamente.");
            Console.WriteLine($"Token obtenido: {token.Token}");
            
        }
        catch
        {
            Console.WriteLine("No se pudo obtener el token desde Entra ID.");
            return;
        }


        Console.WriteLine("Conectando al blob...");

        try
        {
            // 3. Descargar el contenido del blob
            var response = await blobClient.DownloadAsync();

            // 4. Leer el contenido del blob
            using (var streamReader = new StreamReader(response.Value.Content))
            {
                string blobContent = await streamReader.ReadToEndAsync();
                Console.WriteLine("Contenido del blob:");
                Console.WriteLine(blobContent);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error al leer el blob: {ex.Message}");
        }
    }
}
