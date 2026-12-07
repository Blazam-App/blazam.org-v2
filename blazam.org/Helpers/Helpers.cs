using Microsoft.AspNetCore.Components.Forms;
using NetVips;
using System.Net;
using System.Runtime.InteropServices;
using System.Security;
using static MudBlazor.FilterOperator;
namespace blazam.org.Shared
{
    public static class Helpers
    {
        public static bool IsUrlLocalToHost(this string url)
        {
            if (url.StartsWith("https://localhost")) return true;
            if (url == "") return true;
            return url[0] == '/' && (url.Length == 1 ||
                    url[1] != '/' && url[1] != '\\') ||   // "/" or "/foo" but not "//" or "/\"
                    url.Length > 1 &&
                     url[0] == '~' && url[1] == '/';   // "~/" or "~/foo"
        }

        public static bool IsNullOrEmpty(this string? str)
        {
            return str == null || str.Length < 1;
        }

        public static SecureString ToSecureString(this string plainText)
        {
            return new NetworkCredential("", plainText).SecurePassword;
        }
        public static string ToPlainText(this SecureString? secureString)
        {
            if (secureString == null) return string.Empty;
            IntPtr bstrPtr = Marshal.SecureStringToBSTR(secureString);
            try
            {
                var plainText = Marshal.PtrToStringBSTR(bstrPtr);
                if (plainText == null)
                    plainText = string.Empty;
                return plainText;

            }
            finally
            {
                Marshal.ZeroFreeBSTR(bstrPtr);
            }
        }
        /// <summary>
        /// Resizes a raw byte array, assumed to be an image, to a specified maximum dimension, optionally cropping to a square.
        /// </summary>
        /// <param name="rawImage">The byte array containing the image data.</param>
        /// <param name="maxDimension">The maximum dimension (width or height) for the resized image.</param>
        /// <param name="cropToSquare">If true, the image is cropped to a square before resizing. Defaults to false.</param>
        /// <returns>A byte array of the resized image in PNG format, or an empty byte array if the input is null.</returns>
        public static byte[] ResizeRawImage(this byte[] rawImage, int maxDimension, bool cropToSquare = false)
        {
            if (rawImage == null || rawImage.Length == 0)
            {
                return Array.Empty<byte>();
            }

            using var resized = Image.ThumbnailBuffer(
                rawImage,
                maxDimension,
                height: maxDimension,
                crop: cropToSquare ? Enums.Interesting.Centre : Enums.Interesting.None
            );

            return resized.WriteToBuffer(".png");
        }
        public static async Task<byte[]?> ToByteArrayAsync(this IBrowserFile file, int maxReadBytes = 5000000)
        {
            byte[] fileBytes;
            using (var stream = file.OpenReadStream(5000000))
            {
                using (var memoryStream = new MemoryStream())
                {
                    await stream.CopyToAsync(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }
            }
            return fileBytes;
        }
    }
}
