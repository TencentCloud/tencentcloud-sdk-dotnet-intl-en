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

    public class DescribeSecretResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Credential name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretName")]
        public string SecretName{ get; set; }

        /// <summary>
        /// <p>Credential description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>KMS CMK ID used for encryption.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KmsKeyId")]
        public string KmsKeyId{ get; set; }

        /// <summary>
        /// <p>Creator UIN.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUin")]
        public ulong? CreateUin{ get; set; }

        /// <summary>
        /// <p>Credential status: Enabled, Disabled, PendingDelete, Creating, Failed.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>Deletion date, Unix timestamp. The value is 0 for credentials not in the pending deletion status.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeleteTime")]
        public ulong? DeleteTime{ get; set; }

        /// <summary>
        /// <p>Creation date.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>0 -- user-defined credential type; 1 -- database credential type; 2 -- SSH key pair credential type; 3 -- cloud API key (AKSK) credential type (to use this feature, contact cloud assistant to enable the allowlist separately); 4 -- Redis credential type.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecretType")]
        public long? SecretType{ get; set; }

        /// <summary>
        /// <p>Cloud product name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProductName")]
        public string ProductName{ get; set; }

        /// <summary>
        /// <p>Cloud product instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceID")]
        public string ResourceID{ get; set; }

        /// <summary>
        /// <p>Whether to enable rotation: True -- enable rotation; False -- disable rotation.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationStatus")]
        public bool? RotationStatus{ get; set; }

        /// <summary>
        /// <p>Rotation period, in days by default.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RotationFrequency")]
        public long? RotationFrequency{ get; set; }

        /// <summary>
        /// <p>This field is valid when the credential type is SSH key pair credential, and it indicates the name of the SSH key pair credential.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// <p>This field is valid when the credential type is SSH key pair credential, and it indicates the project ID to which the SSH key pair belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectID")]
        public long? ProjectID{ get; set; }

        /// <summary>
        /// <p>This field is valid when the credential type is SSH key pair credential, and it indicates the ID of the CVM instance associated with the SSH key pair.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssociatedInstanceIDs")]
        public string[] AssociatedInstanceIDs{ get; set; }

        /// <summary>
        /// <p>This field is valid when the credential type is cloud API key pair credential, and it indicates the UIN of the user to which the cloud API key pair belongs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUin")]
        public ulong? TargetUin{ get; set; }

        /// <summary>
        /// <p>Additional credential configuration</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdditionalConfig")]
        public string AdditionalConfig{ get; set; }

        /// <summary>
        /// <p>Credential encryption type</p><p>Valid values:</p><ul><li>0: KMS key encryption</li><li>1: Soft key encryption</li></ul><p>Default value: 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptType")]
        public ulong? EncryptType{ get; set; }

        /// <summary>
        /// <p>Credential update status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptSwitching")]
        public bool? EncryptSwitching{ get; set; }

        /// <summary>
        /// <p>Creator uin string</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateUinString")]
        public string CreateUinString{ get; set; }

        /// <summary>
        /// <p>UIN string of the user</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetUinString")]
        public string TargetUinString{ get; set; }

        /// <summary>
        /// <p>Account information of the corresponding cloud product</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountInfoList")]
        public SecretAccountInfo[] AccountInfoList{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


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
            this.SetParamSimple(map, prefix + "SecretType", this.SecretType);
            this.SetParamSimple(map, prefix + "ProductName", this.ProductName);
            this.SetParamSimple(map, prefix + "ResourceID", this.ResourceID);
            this.SetParamSimple(map, prefix + "RotationStatus", this.RotationStatus);
            this.SetParamSimple(map, prefix + "RotationFrequency", this.RotationFrequency);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "ProjectID", this.ProjectID);
            this.SetParamArraySimple(map, prefix + "AssociatedInstanceIDs.", this.AssociatedInstanceIDs);
            this.SetParamSimple(map, prefix + "TargetUin", this.TargetUin);
            this.SetParamSimple(map, prefix + "AdditionalConfig", this.AdditionalConfig);
            this.SetParamSimple(map, prefix + "EncryptType", this.EncryptType);
            this.SetParamSimple(map, prefix + "EncryptSwitching", this.EncryptSwitching);
            this.SetParamSimple(map, prefix + "CreateUinString", this.CreateUinString);
            this.SetParamSimple(map, prefix + "TargetUinString", this.TargetUinString);
            this.SetParamArrayObj(map, prefix + "AccountInfoList.", this.AccountInfoList);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

