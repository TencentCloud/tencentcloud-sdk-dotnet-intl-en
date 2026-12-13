/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Kms.V20190118.Models
{
    using System.Collections.Generic;

    public class GenerateDataKeyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Globally unique identifier of the CMK</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeyId")]
        public string KeyId{ get; set; }

        /// <summary>
        /// <p>Specifies the encryption algorithm and size for generating the data key. Valid values: AES_128 and AES_256. Either KeySpec or NumberOfBytes must be specified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KeySpec")]
        public string KeySpec{ get; set; }

        /// <summary>
        /// <p>Length of the generated data key. If both NumberOfBytes and KeySpec are specified, NumberOfBytes prevails. The minimum value is 1, and the maximum value is 1024. Either KeySpec or NumberOfBytes must be specified.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberOfBytes")]
        public ulong? NumberOfBytes{ get; set; }

        /// <summary>
        /// <p>json string of key/value pairs. If this field is used, the same string must be provided when decrypting the returned DataKey.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionContext")]
        public string EncryptionContext{ get; set; }

        /// <summary>
        /// <p>Public key string in PEM format. RSA2048, RSA3072, RSA4096, and SM2 public keys are supported. It is used to encrypt the Plaintext value in the returned data. If this parameter is left empty, the Plaintext value will not be encrypted.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionPublicKey")]
        public string EncryptionPublicKey{ get; set; }

        /// <summary>
        /// <p>Asymmetric encryption algorithm, used together with EncryptionPublicKey to encrypt the returned data. Currently supported algorithms: SM2 (returns ciphertext in C1C3C2 format), SM2_C1C3C2_ASN1 (returns ciphertext in C1C3C2 ASN1 format), RSAES_PKCS1_V1_5, RSAES_OAEP_SHA_1, and RSAES_OAEP_SHA_256. If this parameter is left empty, SM2 is used by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptionAlgorithm")]
        public string EncryptionAlgorithm{ get; set; }

        /// <summary>
        /// <p>Indicates whether the generated data key is hosted by KMS. 1: Hosted by KMS. 0: Not hosted by KMS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsHostedByKms")]
        public ulong? IsHostedByKms{ get; set; }

        /// <summary>
        /// <p>Name of the data key. This parameter is required when IsHostedByKms is set to 1. When IsHostedByKms is set to 0, this parameter is optional and KMS does not host the key.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataKeyName")]
        public string DataKeyName{ get; set; }

        /// <summary>
        /// <p>Description of the data key, up to 100 bytes</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>HSM cluster ID corresponding to KMS Exclusive Edition. If HsmClusterId is specified, it indicates that the root key is in this cluster, and the system will verify whether KeyId corresponds to HsmClusterId.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HsmClusterId")]
        public string HsmClusterId{ get; set; }

        /// <summary>
        /// <p>List of tags. This parameter is valid only when IsHostedByKms=1 and the data key is hosted by kms.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KeyId", this.KeyId);
            this.SetParamSimple(map, prefix + "KeySpec", this.KeySpec);
            this.SetParamSimple(map, prefix + "NumberOfBytes", this.NumberOfBytes);
            this.SetParamSimple(map, prefix + "EncryptionContext", this.EncryptionContext);
            this.SetParamSimple(map, prefix + "EncryptionPublicKey", this.EncryptionPublicKey);
            this.SetParamSimple(map, prefix + "EncryptionAlgorithm", this.EncryptionAlgorithm);
            this.SetParamSimple(map, prefix + "IsHostedByKms", this.IsHostedByKms);
            this.SetParamSimple(map, prefix + "DataKeyName", this.DataKeyName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "HsmClusterId", this.HsmClusterId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
        }
    }
}

