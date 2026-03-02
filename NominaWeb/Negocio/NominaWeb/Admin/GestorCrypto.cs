using System.Text;
using System.IO;
using System.Security.Cryptography;
using System;

namespace NominaWeb
{
    /// <summary>
    /// Clase para gestionar encriptados y desencriptados
    /// </summary>
    public class GestorCrypto
    {
        
        #region Variables y Propiedades

        /// <summary>
        ///Posibles acciones 
        /// </summary>
        public enum Accion 
        { 
            /// <summary>
            /// Encriptar
            /// </summary>
            Encriptar, 
            /// <summary>
            /// Desencriptar
            /// </summary>
            Desencriptar 
        };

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
            /// <summary>
            /// DES
            /// </summary>
            DES,
            /// <summary>
            /// TripleDES
            /// </summary>
            TripleDES,
            /// <summary>
            /// RC2
            /// </summary>
            RC2,
            /// <summary>
            /// Rijndael
            /// </summary>
            Rijndael
        }

        /// <summary>
        /// Encripción / Desencripción.
        /// </summary>
        public enum CryptoAction
        {
            /// <summary>
            /// Encriptar
            /// </summary>
            Encrypt,
            /// <summary>
            /// Desencriptar
            /// </summary>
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
        /// <param name="p_algoritmo">Establece el algoritmo de Encripción a utilizar.</param>
        public GestorCrypto(CryptoProvider p_algoritmo)
        {
            this.algoritmo = p_algoritmo;
        }

        /// <summary>
        /// Constructor que utiliza las opciones del fichero de configuracion
        /// </summary>
        public GestorCrypto(string NominaOResto)
        {
            // Seleccionamos el proveedor de el fichero de configuración
            if (NominaOResto == "R")
            {
                string sproveedor = "Triple DES"; // GestorConfig.ObtenerClave("CRYPTO_PROVEEDOR", true);

                switch (sproveedor)
                {
                    case "DES":
                        this.algoritmo = GestorCrypto.CryptoProvider.DES;
                        break;
                    case "Triple DES":
                        this.algoritmo = GestorCrypto.CryptoProvider.TripleDES;
                        break;
                    case "RC2":
                        this.algoritmo = GestorCrypto.CryptoProvider.RC2;
                        break;
                    case "Rijndael":
                        this.algoritmo = GestorCrypto.CryptoProvider.Rijndael;
                        break;
                }

                this.IV = "051ry5so"; //GestorConfig.ObtenerClave("CRYPTO_IV", true);
                //this.Key = "AigeGesLaboral2012";  //GestorConfig.ObtenerClave("CRYPTO_KEY", true);
                this.Key = "AigeGeSliga";
            }
            else
            {
                this.algoritmo = GestorCrypto.CryptoProvider.Rijndael;
                this.IV = "cadenaIVAige9182";
                this.Key = "cadenaKEYAige918";
            }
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
        /// <param name="p_ficheroOriginal">Ruta completa del fichero a encriptar</param>
        /// <param name="p_ficheroEncriptado">Ruta completa del fichero encriptado</param>        
        public void EncriptarFichero(string p_ficheroOriginal, 
                                     string p_ficheroEncriptado,
                                     string BorrarFicheroOrigen)
        {
            try
            {
                // verificamos que la llave y el VI han sido proporcionados.
                if (stringKey != null && stringIV != null)
                {
                    // Abrimos el fichero de origen
                    FileStream fsInput = new FileStream(p_ficheroOriginal, FileMode.Open, FileAccess.Read);
                    // Abrimos el fichero destino para encriptar
                    FileStream fsEncrypted = new FileStream(p_ficheroEncriptado, FileMode.Create, FileAccess.Write);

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
                    cryptostream.Close();
                    fsInput.Close();
                    fsEncrypted.Close();

                    // Borramos el fichero origen
                    if (BorrarFicheroOrigen == "S")
                    {
                        System.IO.File.Delete(p_ficheroOriginal);
                    }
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
        /// <param name="p_ficheroEncriptado">Ruta completa del fichero encriptado</param>
        /// <param name="p_ficheroDestino">Ruta completa del fichero desencriptado que se desea generar</param>
        public void DesencriptarFichero(string p_ficheroEncriptado, string p_ficheroDestino)
        {
            // verificamos que la llave y el VI han sido proporcionados.
            if (stringKey != null && stringIV != null)
            {
                byte[] key = MakeKeyByteArray();
                byte[] IV = MakeIVByteArray();

                FileStream fsread = new FileStream(p_ficheroEncriptado, FileMode.Open, FileAccess.Read);
                MemoryStream fsDesEncrypted = new MemoryStream();


                CryptoServiceProvider cryptoProvider = new CryptoServiceProvider((CryptoServiceProvider.CryptoProvider)this.algoritmo,
                    CryptoServiceProvider.CryptoAction.Desencrypt);
                ICryptoTransform desdecrypt = cryptoProvider.GetServiceProvider(key, IV);

                CryptoStream cryptostreamDecr = new CryptoStream(fsDesEncrypted, desdecrypt, CryptoStreamMode.Write);
                //Print the contents of the decrypted file.
                byte[] bytearrayinput = new byte[fsread.Length];
                fsread.Read(bytearrayinput, 0, bytearrayinput.Length);
                cryptostreamDecr.Write(bytearrayinput, 0, bytearrayinput.Length);
                //cryptostreamDecr.FlushFinalBlock();                    
                cryptostreamDecr.Close();
                fsread.Close();

                Byte[] _buffer = fsDesEncrypted.GetBuffer();
                File.WriteAllBytes(p_ficheroDestino, _buffer);

                //fsDesEncrypted.Close();

            }

        }

        /// <summary>
        /// Devuelve la cadena encriptada mediante TripleDES
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos encriptar</param>
        /// <returns>Cadena pasada como parámetro ya encriptada</returns>
        private string EncriptarCadenaTDES(string p_cadena)
        {
            return CryptoServiceProvider.EncryptKey(p_cadena);
        }
        /// <summary>
        /// Devuelve la cadena desencriptada mediante TripleDES
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos desencriptar</param>
        /// <returns>Cadena pasada como parámetro ya desencriptada</returns>
        private string DesencriptarCadenaTDES(string p_cadena)
        {
            return CryptoServiceProvider.DecryptKey(p_cadena);
        }
        
        
        
        #endregion

        #region Metodos estáticos

        /// <summary>
        /// Devuelve la cadena encriptada
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos encriptar</param>
        /// <returns>Cadena pasada como parámetro ya encriptada</returns>
        public static string Encriptar(string p_cadena)
        {
            return GestorCrypto.Encriptar(p_cadena, true);
        }
        /// <summary>
        /// Devuelve la cadena encriptada
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos encriptar</param>
        /// <param name="p_Semicrol">Utilizar conversión de Semicrol (true=SI/false=NO)</param>
        /// <returns>Cadena pasada como parámetro ya encriptada</returns>
        public static string Encriptar(string p_cadena, bool p_Semicrol)
        {
            //if (p_Semicrol == true)
            //{
            //    return Encriptador.Encriptar(p_cadena);
            //}
            //else
            //{
                return CryptoServiceProvider.EncryptKey(p_cadena);
            //}
        }
        /// <summary>
        /// Devuelve la cadena desencriptada
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos desencriptar</param>
        /// <param name="p_Semicrol">Utilizar conversión de Semicrol (true=SI/false=NO)</param>
        /// <returns>Cadena pasada como parámetro ya desencriptada</returns>
        public static string Desencriptar(string p_cadena)
        {
            return GestorCrypto.Desencriptar(p_cadena, true);
        }
        /// <summary>
        /// Devuelve la cadena desencriptada
        /// </summary>
        /// <param name="p_cadena">Cadena que deseamos desencriptar</param>
        /// <param name="p_Semicrol">Utilizar conversión de Semicrol (true=SI/false=NO)</param>
        /// <returns>Cadena pasada como parámetro ya desencriptada</returns>
        public static string Desencriptar(string p_cadena, bool p_Semicrol)
        {
            //if (p_Semicrol == true)
            //{
            //    return Encriptador.Desencriptar(p_cadena);
            //}
            //else
            //{
                return CryptoServiceProvider.DecryptKey(p_cadena);
            //}

        }
        
        #endregion

    }

    internal class CryptoServiceProvider
    {

        #region Propiedades, variables y enumeraciones

        private static byte[] IVSemicrol = System.Text.Encoding.UTF8.GetBytes("l4rc5m6s");
        private static byte[] KeySemicrol = System.Text.Encoding.UTF8.GetBytes("s1m2cr3l");

        private static byte[] IV = System.Text.Encoding.UTF8.GetBytes("AMIS051ry5AUFY4RtMbxz287s30");
        private static byte[] Key = System.Text.Encoding.UTF8.GetBytes("?-051ry50lsegialxxpWWHs710VsB4DU");

        // proveedor de cifrado.
        private CryptoProvider algoritmo;
        // acción a realizar
        private CryptoAction cAction;

        // Lista con las posibles acciones a realizar dentro de la clase.
        internal enum CryptoAction
        {
            Encrypt,  // Cifrar
            Desencrypt  // Descifrar
        }

        // Lista con los proveedores de cifrado que proporciona la clase.
        internal enum CryptoProvider
        {
            DES,
            TripleDES,
            RC2,
            Rijndael
        }

        
        #endregion

        #region Constructores

        /// <summary>
        /// Contructor por defecto.
        /// </summary>
        /// <param name="alg">Proveedor (algoritmo) seleccionado.</param>
        /// <param name="action">Acción a realizar.</param>
        internal CryptoServiceProvider(CryptoProvider alg, CryptoAction action)
        {
            // asignamos las opciones seleccionadas.
            // proveedor (algoritmo) de encripción y acción a realizar.
            this.algoritmo = alg;
            this.cAction = action;
        }
        
        #endregion

        #region Metodos

        public static string EncryptKey(string cadena)
        {

            //arreglo de bytes donde guardaremos la llave
            byte[] keyArray;
            
            //arreglo de bytes donde guardaremos el texto que vamos a encriptar
            byte[] Arreglo_a_Cifrar = UTF8Encoding.UTF8.GetBytes(cadena);

            ////se utilizan las clases de encriptación provistas por el Framework Algoritmo MD5
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
            
            ////se guarda la llave para que se le realice hashing
            keyArray = hashmd5.ComputeHash(CryptoServiceProvider.Key);
            hashmd5.Clear();

            //Algoritmo 3DAS
            TripleDESCryptoServiceProvider _tdes = new TripleDESCryptoServiceProvider();

            _tdes.Key = keyArray;
            _tdes.Mode = CipherMode.CBC;
            _tdes.Padding = PaddingMode.PKCS7;

            //se empieza con la transformación de la cadena
            ICryptoTransform cTransform = _tdes.CreateEncryptor(keyArray, CryptoServiceProvider.IV);

            //arreglo de bytes donde se guarda la cadena cifrada
            byte[] _arrResultado = cTransform.TransformFinalBlock(Arreglo_a_Cifrar, 0, Arreglo_a_Cifrar.Length);

            _tdes.Clear();

            //se regresa el resultado en forma de una cadena
            return Convert.ToBase64String(_arrResultado, 0, _arrResultado.Length);

        }
        public static string DecryptKey(string clave)
        {

            byte[] keyArray;
            //convierte el texto en una secuencia de bytes
            byte[] Array_a_Descifrar = Convert.FromBase64String(clave);

            //se llama a las clases que tienen los algoritmos de encriptación se le aplica hashing algoritmo MD5
            MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

            keyArray = hashmd5.ComputeHash(CryptoServiceProvider.Key);

            hashmd5.Clear();

            TripleDESCryptoServiceProvider _tdes = new TripleDESCryptoServiceProvider();

            _tdes.Key = keyArray;
            _tdes.Mode = CipherMode.CBC;
            _tdes.Padding = PaddingMode.PKCS7;

            ICryptoTransform cTransform = _tdes.CreateDecryptor(keyArray, CryptoServiceProvider.IV);

            byte[] _resArr = cTransform.TransformFinalBlock(Array_a_Descifrar, 0, Array_a_Descifrar.Length);

            _tdes.Clear();

            //se regresa en forma de cadena
            return UTF8Encoding.UTF8.GetString(_resArr);

        }

        /// <summary>
        /// Define un objeto para la operaciones básicas de transformaciones
        /// criptográficas.
        /// </summary>
        /// <param name="Key">Clave de encriptación.</param>
        /// <param name="IV">Vector de inicialización.</param>
        /// <returns>Devuelve el objeto que implementa la interfaz ICryptoTransform.
        /// </returns>
        internal ICryptoTransform GetServiceProvider(byte[] Key, byte[] IV)
        {
            // creamos la variable que contendrá al objeto ICryptoTransform.
            ICryptoTransform transform = null;

            // dependiendo del algoritmo seleccionado, se devuelve el objeto adecuado.
            switch (this.algoritmo)
            {
                // Algoritmo DES.
                case CryptoProvider.DES:
                    DESCryptoServiceProvider des = new DESCryptoServiceProvider();
                    // dependiendo de la acción a realizar.
                    // creamos el objeto adecuado.
                    switch (cAction)
                    {
                        case CryptoAction.Encrypt:  // si estamos cifrando,
                            // creamos el objeto cifrador. 
                            transform = des.CreateEncryptor(Key, IV);
                            break;
                        case CryptoAction.Desencrypt: // sí estamos descifrando,
                            // creamos el objeto descifrador.
                            transform = des.CreateDecryptor(Key, IV);
                            break;
                    }
                    return transform;  // devolvemos el objeto transform correspondiente.
                // algoritmo TripleDES.
                case CryptoProvider.TripleDES:
                    TripleDESCryptoServiceProvider des3 = new TripleDESCryptoServiceProvider();
                    switch (cAction)
                    {
                        case CryptoAction.Encrypt:
                            transform = des3.CreateEncryptor(Key, IV);
                            break;
                        case CryptoAction.Desencrypt:
                            transform = des3.CreateDecryptor(Key, IV);
                            break;
                    }
                    return transform;
                // algoritmo RC2.
                case CryptoProvider.RC2:
                    RC2CryptoServiceProvider rc2 = new RC2CryptoServiceProvider();
                    switch (cAction)
                    {
                        case CryptoAction.Encrypt:
                            transform = rc2.CreateEncryptor(Key, IV);
                            break;
                        case CryptoAction.Desencrypt:
                            transform = rc2.CreateDecryptor(Key, IV);
                            break;
                    }
                    return transform;
                // algoritmo Rijndael.
                case CryptoProvider.Rijndael:
                    Rijndael rijndael = new RijndaelManaged();
                    switch (cAction)
                    {
                        case CryptoAction.Encrypt:
                            transform = rijndael.CreateEncryptor(Key, IV);
                            break;
                        case CryptoAction.Desencrypt:
                            transform = rijndael.CreateDecryptor(Key, IV);
                            break;
                    }
                    return transform;
                default:
                    // en caso que no exista el proveedor seleccionado, generamos
                    // una excepción para informarlo.
                    throw new CryptographicException("Error al inicializar al proveedor de cifrado");
            }
        }
        
        #endregion    
    }

}
