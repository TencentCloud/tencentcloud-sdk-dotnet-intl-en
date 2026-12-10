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

    public class SecretMetadata : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Credential name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>Description of the credential</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>KMS KeyId used to encrypt the credential</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyId")]
        public string KmsKeyId{ get; set; }

        /// <summary>
        /// <p>Creator UIN</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUin")]
        public ulong? CreateUin{ get; set; }

        /// <summary>
        /// <p>Credential status: Enabled, Disabled, PendingDelete, Creating, Failed</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Deletion date of the credential, valid when the status is PendingDelete, in unix timestamp</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteTime")]
        public ulong? DeleteTime{ get; set; }

        /// <summary>
        /// <p>Creation time of the credential, in unix timestamp</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>KMS CMK type used to encrypt the credential. DEFAULT indicates the default key created by SecretsManager, and CUSTOMER indicates a user-specified key</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyType")]
        public string KmsKeyType{ get; set; }

        /// <summary>
        /// <p>1: -- Rotation enabled; 0: -- Rotation disabled</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationStatus")]
        public long? RotationStatus{ get; set; }

        /// <summary>
        /// <p>Start time of the next rotation, in unix timestamp</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextRotationTime")]
        public ulong? NextRotationTime{ get; set; }

        /// <summary>
        /// <p>0: -- User-defined credential; <br>1: -- Cloud product credential; <br>2: -- SSH key pair credential; <br>3: -- Cloud API key pair credential; <br>4: -- Redis credential;</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretType")]
        public long? SecretType{ get; set; }

        /// <summary>
        /// <p>Cloud product name, effective only when SecretType is 1, that is, the credential type is cloud product credential</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>Effective when the credential type is SSH key pair credential, used to indicate the name of the SSH key pair credential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>Effective when the credential type is SSH key pair credential, used to indicate the project ID to which the SSH key pair belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectID")]
        public long? ProjectID{ get; set; }

        /// <summary>
        /// <p>Effective when the credential type is SSH key pair credential, used to indicate the ID of the CVM instance associated with the SSH key pair.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociatedInstanceIDs")]
        public string[] AssociatedInstanceIDs{ get; set; }

        /// <summary>
        /// <p>Effective when the credential type is cloud API key pair credential, used to indicate the UIN of the user to which the cloud API key pair belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUin")]
        public ulong? TargetUin{ get; set; }

        /// <summary>
        /// <p>Rotation frequency, in days, effective when rotation is enabled.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationFrequency")]
        public long? RotationFrequency{ get; set; }

        /// <summary>
        /// <p>ID of the cloud product instance corresponding to the cloud product credential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceID")]
        public string ResourceID{ get; set; }

        /// <summary>
        /// <p>User-specified start time of rotation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationBeginTime")]
        public string RotationBeginTime{ get; set; }

        /// <summary>
        /// <p>Credential encryption type</p><p>Valid values:</p><ul><li>0: KMS key encryption</li><li>1: Soft key encryption</li></ul><p>Default value: 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptType")]
        public ulong? EncryptType{ get; set; }

        /// <summary>
        /// <p>Credential key encryption switching in progress</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptSwitching")]
        public bool? EncryptSwitching{ get; set; }

        /// <summary>
        /// <p>Creator UIN string</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUinString")]
        public string CreateUinString{ get; set; }

        /// <summary>
        /// <p>Owner UIN string</p><p>Used for compatibility with uint64 to prevent precision loss</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUinString")]
        public string TargetUinString{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SecretName", this.SecretName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "KmsKeyId", this.KmsKeyId);
            this.SetParamSimple(map, prefix + "CreateUin", this.CreateUin);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "DeleteTime", this.DeleteTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "KmsKeyType", this.KmsKeyType);
            this.SetParamSimple(map, prefix + "RotationStatus", this.RotationStatus);
            this.SetParamSimple(map, prefix + "NextRotationTime", this.NextRotationTime);
            this.SetParamSimple(map, prefix + "SecretType", this.SecretType);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "ProjectID", this.ProjectID);
            this.SetParamArraySimple(map, prefix + "AssociatedInstanceIDs.", this.AssociatedInstanceIDs);
            this.SetParamSimple(map, prefix + "TargetUin", this.TargetUin);
            this.SetParamSimple(map, prefix + "RotationFrequency", this.RotationFrequency);
            this.SetParamSimple(map, prefix + "ResourceID", this.ResourceID);
            this.SetParamSimple(map, prefix + "RotationBeginTime", this.RotationBeginTime);
            this.SetParamSimple(map, prefix + "EncryptType", this.EncryptType);
            this.SetParamSimple(map, prefix + "EncryptSwitching", this.EncryptSwitching);
            this.SetParamSimple(map, prefix + "CreateUinString", this.CreateUinString);
            this.SetParamSimple(map, prefix + "TargetUinString", this.TargetUinString);
        }
    }
}

