using System;
using System.Text;
using System.IO;
using System.Security.Cryptography;

namespace NominaWeb
{
    public class Crypto
    {
        #region Variables y Propiedades

        // Posibles acciones
        public enum Accion { Encriptar, Desencriptar };
        // Establecemos las variables privadas que contendrán
        // la llave de encripción así como el vector de inicialización.
        private string stringKey;
        private string stringIV;
        // Acción a ejecutar dentro de los métodos.
        private CryptoProvider algoritmo;

        /// <summary>
        /// Proveedores del Servicio de criptografía.
        /// </summary>
        public enum CryptoProvider
        {
            DES,
            TripleDES,
            RC2,
            Rijndael
        }

        /// <summary>
        /// Encripción / Desencripción.
        /// </summary>
        public enum CryptoAction
        {
            Encrypt,
            Desencrypt
        }

        /// <summary>
        /// Propiedad para la llave del algoritmo 
        /// (DES: 8B, TripleDES: 16-24B, RC2: 8-16B, Rijndael: 16-32B)
        /// </summary>
        public string Key
        {
            get
            {
                return stringKey;
            }
            set
            {
                stringKey = value;
            }
        }
        /// <summary>
        /// Propiedad para el vector de inicializacion
        /// (DES: 8B, TripleDES: 8B, RC2: 8B, Rijndael: 16B)
        /// </summary>
        public string IV
        {
            get
            {
                return stringIV;
            }
            set
            {
                stringIV = value;
            }
        }
        #endregion

        #region Constructores
        /// <summary>
        /// Constructor por defecto.
        /// </summary>
        /// <param name="alg">Establece el algoritmo de Encripción a utilizar.</param>
        public Crypto(CryptoProvider alg)
        {
            this.algoritmo = alg;
        }

        /// <summary>
        /// Constructor que utiliza las opciones del fichero de configuracion
        /// </summary>
        public Crypto()
        {
            // Seleccionamos el proveedor de el fichero de configuración

            string sproveedor = Properties.Settings.Default.CryptoProvider;

            switch (sproveedor)
            {
                case "DES":
                    this.algoritmo = Crypto.CryptoProvider.DES;
                    break;
                case "Triple DES":
                    this.algoritmo = Crypto.CryptoProvider.TripleDES;
                    break;
                case "RC2":
                    this.algoritmo = Crypto.CryptoProvider.RC2;
                    break;
                case "Rijndael":
                    this.algoritmo = Crypto.CryptoProvider.Rijndael;
                    break;
            }

            this.IV = "051ry5so";
            this.Key = "AigeGesLaboral2012";

            this.IV = Properties.Settings.Default.CryptoIV;
            this.Key = Properties.Settings.Default.CryptoKey;

        }

        #endregion

        #region Metodos Privados
        /// <summary>
        /// Convierte los valores de tipo string, de la llave de cifrado
        /// en sus correspondiente byte array.
        /// </summary>
        /// <returns>Devuelve el arreglo de bytes correspondiente a la llave de cifrado.</returns>
        private byte[] MakeKeyByteArray()
        {
            // dependiendo del algoritmo utilizado.
            switch (this.algoritmo)
            {
                // para los algoritmos
                case CryptoProvider.DES:
                case CryptoProvider.RC2:
                    // verificamos que la longitud no sea menor que 8 bytes,
                    if (stringKey.Length < 8)
                        // de ser así, completamos la cadena hasta un valor válido
                        stringKey = stringKey.PadRight(8);
                    else if (stringKey.Length > 8)// si la cadena supera los 8 bytes,
                        // truncamos la cadena dejándola en 8 bytes.
                        stringKey = stringKey.Substring(0, 8);
                    break;
                // para los algoritmos
                case CryptoProvider.TripleDES:
                case CryptoProvider.Rijndael:
                    // verificamos que la longitud no sea menor a 16 bytes
                    if (stringKey.Length < 16)
                        // de ser así, completamos la cadena hasta esos 16 bytes.
                        stringKey = stringKey.PadRight(16);
                    else if (stringKey.Length > 16)//longitud es mayor a 16 bytes,
                        // truncamos la cadena dejándola en 16 bytes.
                        stringKey = stringKey.Substring(0, 16);
                    break;
            }

            // utilizando los métodos del namespace System.Text, 
            // convertimos la cadena de caracteres en un arreglo de bytes
            // mediante el método GetBytes() del sistema de codificación UTF.
            return Encoding.UTF8.GetBytes(stringKey);
        }

        /// <summary>
        /// Convierte los valores de tipo string, del vector de inicialización
        /// en sus correspondiente byte array.
        /// </summary>
        /// <returns>Devuelve el arreglo de bytes correspondiente al VI.</returns>
        private byte[] MakeIVByteArray()
        {
            // dependiendo del algoritmo utilizado.
            switch (this.algoritmo)
            {
                // para los algoritmos 
                case CryptoProvider.DES:
                case CryptoProvider.RC2:
                case CryptoProvider.TripleDES:
                    // verificamos que la longitud no sea menor que 8 bytes, 
                    if (stringIV.Length < 8)
                        // de ser así, completamos la cadena hasta un valor válido
                        stringIV = stringIV.PadRight(8);
                    else if (stringIV.Length > 8)//si la cadena supera los 8 bytes,
                        // truncamos la cadena dejándola en 8 bytes.
                        stringIV = stringIV.Substring(0, 8);
                    break;
                case CryptoProvider.Rijndael:
                    // verificamos que la longitud no sea menor que 16 bytes,
                    if (stringIV.Length < 16)
                        // de ser así, completamos la cadena hasta un valor válido
                        stringIV = stringIV.PadRight(16);
                    else if (stringIV.Length > 16)//si la cadena supera los 16 bytes,
                        // truncamos la cadena dejándola en 16 bytes.
                        stringIV = stringIV.Substring(0, 16);
                    break;
            }

            // utilizando los métodos del namespace System.Text, 
            // convertimos la cadena de caracteres en un arreglo de bytes
            // mediante el método GetBytes() del sistema de codificación UTF.
            return Encoding.UTF8.GetBytes(stringIV);
        }

        #endregion

        #region Metodos Publicos

        /// <summary>
        /// Encriptar un fichero
        /// </summary>
        /// <param name="sInputFilename">Fichero a encriptar</param>
        /// <param name="sOutputFilename">Fichero encriptado</param>        
        public void EncriptarFichero(ManagerNomina _mn, string sInputFilename, string sOutputFilename)
        {
            try
            {
                // verificamos que la llave y el VI han sido proporcionados.
                if (stringKey != null && stringIV != null)
                {
                    // Abrimos el fichero de origen
                    FileStream fsInput = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                    // Abrimos el fichero destino para encriptar
                    FileStream fsEncrypted = new FileStream(sOutputFilename, FileMode.Create, FileAccess.Write);

                    byte[] key = MakeKeyByteArray();
                    byte[] IV = MakeIVByteArray();

                    CryptoServiceProvider cryptoProvider = new CryptoServiceProvider((CryptoServiceProvider.CryptoProvider)this.algoritmo,
                    CryptoServiceProvider.CryptoAction.Encrypt);
                    ICryptoTransform desencrypt = cryptoProvider.GetServiceProvider(key, IV);

                    CryptoStream cryptostream = new CryptoStream(fsEncrypted,
                                                                 desencrypt,
                                                                 CryptoStreamMode.Write);



                    //byte[] bytearrayinput = File.ReadAllBytes(sInputFilename);
                    byte[] bytearrayinput = new byte[fsInput.Length];
                    fsInput.Read(bytearrayinput, 0, bytearrayinput.Length);
                    cryptostream.Write(bytearrayinput, 0, bytearrayinput.Length);
                    //cryptostream.FlushFinalBlock();
                    cryptostream.Flush();
                    cryptostream.Close();
                    fsInput.Close();
                    fsEncrypted.Close();

                    // Borramos el fichero origen
                    System.IO.File.Delete(sInputFilename);

                    // Crear carpetas en destino, si es necesario
                    string[] Args = sOutputFilename.Split(new Char[] { '\\' });
                    string _compro = _mn.login_datos.instalacion_datos.RutaNominas;
                    for (int i = (Args.Length - 6); i < (Args.Length - 1); i++)
                    {
                        // Crear el directorio si es necesario
                        _compro = _compro + "\\" + Args[i];
                        DirectoryInfo ElDirectorio = new DirectoryInfo(@_compro);
                        if (ElDirectorio.Exists == false)
                        {
                            ElDirectorio.Create();
                        }
                    }

                    _compro = _compro + "\\" + Args[Args.Length - 1];
                    FileInfo _aver = new FileInfo(@_compro);
                    if (_aver.Exists == true)
                    {
                        _aver.Delete();
                    }
                    FileInfo _orig = new FileInfo(sOutputFilename);
                    _orig.CopyTo(_compro);
                }
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// Desencriptar el fichero
        /// </summary>
        /// <param name="sInputFilename">Fichero desencriptado</param>        
        public MemoryStream DesencriptarFichero(string sInputFilename)
        {
            //try
            //{
            // verificamos que la llave y el VI han sido proporcionados.
            if (stringKey != null && stringIV != null)
            {
                byte[] key = MakeKeyByteArray();
                byte[] IV = MakeIVByteArray();

                FileStream fsread = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                MemoryStream fsDesEncrypted = new MemoryStream();


                CryptoServiceProvider cryptoProvider = new CryptoServiceProvider((CryptoServiceProvider.CryptoProvider)this.algoritmo,
                    CryptoServiceProvider.CryptoAction.Desencrypt);
                ICryptoTransform desdecrypt = cryptoProvider.GetServiceProvider(key, IV);

                CryptoStream cryptostreamDecr = new CryptoStream(fsDesEncrypted, desdecrypt, CryptoStreamMode.Write);
                //Print the contents of the decrypted file.
                byte[] bytearrayinput = new byte[fsread.Length];
                fsread.Read(bytearrayinput, 0, bytearrayinput.Length);
                cryptostreamDecr.Write(bytearrayinput, 0, bytearrayinput.Length);
                cryptostreamDecr.FlushFinalBlock();
                cryptostreamDecr.Close();
                fsread.Close();
                //fsDesEncrypted.Close();
                return fsDesEncrypted;

            }

            return null;
            //}
            //catch
            //{
            //    return null;
            //}

        }

        /// <summary>
        /// Obtiene el contenido de un fichero como byte[]. 
        /// Si el fichero está encriptado lo desencripta primero.
        /// </summary>
        /// <param name="sInputFilename">Ruta completa del fichero</param>
        /// <returns>byte[] con el contenido del fichero (desencriptado si estaba encriptado)</returns>
        public static byte[] ObtenerContenidoFichero(string sInputFilename)
        {
            try
            {

                Crypto _cr = new Crypto();

                // verificamos que la llave y el VI han sido proporcionados.
                if (_cr.Key != null && _cr.IV != null)
                {
                    byte[] _retorno = null;
                    byte[] key = _cr.MakeKeyByteArray();
                    byte[] IV = _cr.MakeIVByteArray();

                    FileStream fsread = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                    MemoryStream fsDesEncrypted = new MemoryStream();
                    CryptoServiceProvider cryptoProvider =
                            new CryptoServiceProvider((CryptoServiceProvider.CryptoProvider)_cr.algoritmo,
                                                       CryptoServiceProvider.CryptoAction.Desencrypt);
                    ICryptoTransform desdecrypt = cryptoProvider.GetServiceProvider(key, IV);
                    CryptoStream cryptostreamDecr = new CryptoStream(fsDesEncrypted, desdecrypt, CryptoStreamMode.Write);

                    //Print the contents of the decrypted file.
                    byte[] bytearrayinput = new byte[fsread.Length];
                    fsread.Read(bytearrayinput, 0, bytearrayinput.Length);
                    cryptostreamDecr.Write(bytearrayinput, 0, bytearrayinput.Length);
                    cryptostreamDecr.FlushFinalBlock();
                    _retorno = fsDesEncrypted.ToArray();

                    cryptostreamDecr.Close();
                    fsread.Close();
                    fsDesEncrypted.Close();

                    return _retorno;

                }
                return null;
            }
            catch
            {
                try
                {
                    //Error al devolver datos encriptados.
                    return File.ReadAllBytes(sInputFilename);
                }
                catch
                {
                    return null;
                }
            }
        }

        #endregion

        public void EncriptarFicheroNominaUploader(ManagerNomina _mn, string CarpetaDestinoNomina, string sInputFilename, string sOutputFilename)
        {
            try
            {
                // verificamos que la llave y el VI han sido proporcionados.
                if (stringKey != null && stringIV != null)
                {
                    // Abrimos el fichero de origen
                    FileStream fsInput = new FileStream(sInputFilename, FileMode.Open, FileAccess.Read);
                    // Abrimos el fichero destino para encriptar
                    FileStream fsEncrypted = new FileStream(sOutputFilename, FileMode.Create, FileAccess.Write);

                    byte[] key = MakeKeyByteArray();
                    byte[] IV = MakeIVByteArray();

                    CryptoServiceProvider cryptoProvider = new CryptoServiceProvider((CryptoServiceProvider.CryptoProvider)this.algoritmo,
                    CryptoServiceProvider.CryptoAction.Encrypt);
                    ICryptoTransform desencrypt = cryptoProvider.GetServiceProvider(key, IV);

                    CryptoStream cryptostream = new CryptoStream(fsEncrypted,
                                                                 desencrypt,
                                                                 CryptoStreamMode.Write);



                    //byte[] bytearrayinput = File.ReadAllBytes(sInputFilename);
                    byte[] bytearrayinput = new byte[fsInput.Length];
                    fsInput.Read(bytearrayinput, 0, bytearrayinput.Length);
                    cryptostream.Write(bytearrayinput, 0, bytearrayinput.Length);
                    //cryptostream.FlushFinalBlock();
                    cryptostream.Flush();
                    cryptostream.Close();
                    fsInput.Close();
                    fsEncrypted.Close();

                    // Crear carpetas en destino, si es necesario
                    string[] Args = sOutputFilename.Split(new Char[] { '\\' });
                    string _compro = CarpetaDestinoNomina;
                    if (_mn != null)
                    {
                        if (_mn.login_datos != null)
                        {
                            if (_mn.login_datos.instalacion_datos != null)
                            {
                                if (string.IsNullOrEmpty(_mn.login_datos.instalacion_datos.RutaNominas) == false)
                                {
                                    _compro = _mn.login_datos.instalacion_datos.RutaNominas;
                                }
                            }
                        }
                    }
                    for (int i = (Args.Length - 6); i < (Args.Length - 1); i++)
                    {
                        // Crear el directorio si es necesario
                        _compro = _compro + "\\" + Args[i];
                        DirectoryInfo ElDirectorio = new DirectoryInfo(@_compro);
                        if (ElDirectorio.Exists == false)
                        {
                            ElDirectorio.Create();
                        }
                    }

                    //_compro = _compro + "\\" + Args[Args.Length - 1];
                    //FileInfo _aver = new FileInfo(@_compro);
                    //if (_aver.Exists == true)
                    //{
                    //    _aver.Delete();
                    //}
                    //FileInfo _orig = new FileInfo(sOutputFilename);
                    //_orig.CopyTo(_compro);

                    // Borramos el fichero origen
                    System.IO.File.Delete(sInputFilename);
                }
            }
            catch
            {
                throw;
            }
        }

        #region NUEVO
        public byte[] EncryptStringToBytes_Aes(string plainText)
        {
            byte[] Key = null, IV = null;
           

            //byte[] Key = Encoding.Default.GetBytes(_Key);
            //byte[] IV = Encoding.Default.GetBytes(_IV);
            // Check arguments.
            if (plainText == null || plainText.Length <= 0)
                throw new ArgumentNullException("plainText");
            //if (Key == null || Key.Length <= 0)
            //    throw new ArgumentNullException("Key");
            //if (IV == null || IV.Length <= 0)
            //    throw new ArgumentNullException("IV");
            byte[] encrypted;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                //aesAlg.Key = Key;
                //aesAlg.IV = IV;
                aesAlg.GenerateKey();
                aesAlg.GenerateIV();
                Key = aesAlg.Key;
                IV = aesAlg.IV;

                // Create an encryptor to perform the stream transform.
                ICryptoTransform encryptor = aesAlg.CreateEncryptor(Key, IV);

                // Create the streams used for encryption.
                using (MemoryStream msEncrypt = new MemoryStream())
                {
                    using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                    {
                        using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                        {
                            //Write all data to the stream.
                            swEncrypt.Write(plainText);
                        }
                        encrypted = msEncrypt.ToArray();
                    }
                }

            }

            // Return the encrypted bytes from the memory stream.
            return encrypted;
        }

        public string DecryptStringFromBytes_Aes(byte[] cipherText)
        {
            //byte[] Key = Encoding.Default.GetBytes(_Key);
            //byte[] IV = Encoding.Default.GetBytes(_IV);
            byte[] Key = null, IV = null;
           
            // Check arguments.
            if (cipherText == null || cipherText.Length <= 0)
                throw new ArgumentNullException("cipherText");
            //if (Key == null || Key.Length <= 0)
            //    throw new ArgumentNullException("Key");
            //if (IV == null || IV.Length <= 0)
            //    throw new ArgumentNullException("IV");

            // Declare the string used to hold
            // the decrypted text.
            string plaintext = null;

            // Create an Aes object
            // with the specified key and IV.
            using (Aes aesAlg = Aes.Create())
            {
                //aesAlg.Key = Key;
                //aesAlg.IV = IV;
                aesAlg.GenerateKey();
                aesAlg.GenerateIV();
                Key = aesAlg.Key;
                IV = aesAlg.IV;

                // Create a decryptor to perform the stream transform.
                //ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);
                ICryptoTransform decryptor = aesAlg.CreateDecryptor(Key, IV);

                // Create the streams used for decryption.
                using (MemoryStream msDecrypt = new MemoryStream(cipherText))
                {
                    using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                    {
                        using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                        {
                            // Read the decrypted bytes from the decrypting stream
                            // and place them in a string.
                            try
                            {
                                plaintext = srDecrypt.ReadToEnd();
                            }
                            catch (Exception Ex)
                            {
                                Console.WriteLine(Ex.Message);
                            }
                        }

                        
                    }
                    
                }

            }

            return plaintext;
        }
    }
    #endregion
}

