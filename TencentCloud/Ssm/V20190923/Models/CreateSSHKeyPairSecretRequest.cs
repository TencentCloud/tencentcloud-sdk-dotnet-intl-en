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

namespace TencentCloud.Ssm.V20190923.Models
{
    using System.Collections.Generic;

    public class CreateSSHKeyPairSecretRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Credential name. It must be unique within the same region and can contain up to 128 bytes. It can contain only letters, digits, hyphens (-), and underscores (_), and must start with a letter or digit.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>ID of the project to which the SSH key pair belongs after creation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public long? ProjectId{ get; set; }

        /// <summary>
        /// <p>Description used to describe the purpose and other details. It can contain up to 2,048 bytes.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Specifies the KMS CMK used to encrypt the credential.<br>If this parameter is empty, the CMK created by Secrets Manager by default is used for encryption.<br>You can also specify a KMS CMK created in the same region for encryption.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyId")]
        public string KmsKeyId{ get; set; }

        /// <summary>
        /// <p>Tag list.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>User-defined name of the SSH key pair. It can contain digits, letters, and underscores (_), must start with a digit or letter, and can contain up to 25 characters.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SSHKeyName")]
        public string SSHKeyName{ get; set; }

        /// <summary>
        /// <p>ID of the dedicated KMS cluster. This parameter is valid only when KmsKeyId is empty and a valid HsmClusterId exists in KMS.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsHsmClusterId")]
        public string KmsHsmClusterId{ get; set; }

        /// <summary>
        /// <p>Credential encryption type</p><p>Valid values:</p><ul><li>0: KMS key</li><li>1: Software key</li></ul><p>Default value: 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptType")]
        public ulong? EncryptType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "KmsKeyId", this.KmsKeyId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "SSHKeyName", this.SSHKeyName);
            this.SetParamSimple(map, prefix + "KmsHsmClusterId", this.KmsHsmClusterId);
            this.SetParamSimple(map, prefix + "EncryptType", this.EncryptType);
        }
    }
}

