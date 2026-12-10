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

namespace TencentCloud.Tcss.V20201101.Models
{
    using System.Collections.Generic;

    public class AddAssetImageRegistryRegistryDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Repository Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Username.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Password.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Warehouse url
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Repository type. Valid values: harbor, quay, jfrog, aws, azure, and other-tcr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string RegistryType{ get; set; }

        /// <summary>
        /// Network type. List: public
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public string NetType{ get; set; }

        /// <summary>
        /// Warehouse version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryVersion")]
        public string RegistryVersion{ get; set; }

        /// <summary>
        /// Region, list: default.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryRegion")]
        public string RegistryRegion{ get; set; }

        /// <summary>
        /// Speed limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeedLimit")]
        public long? SpeedLimit{ get; set; }

        /// <summary>
        /// 0: Secure Mode (Certificate Verification) (Default); 1: Insecure Mode (Skip Certificate Verification)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Insecure")]
        public ulong? Insecure{ get; set; }

        /// <summary>
        /// Record ID of Connectivity Check
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectConfig")]
        public ConnDetectConfig[] ConnDetectConfig{ get; set; }

        /// <summary>
        /// Whether authorization and scanning are performed automatically. For full synchronization, only images of the latest version are involved. For incremental synchronization, all new images are involved.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedScan")]
        public bool? NeedScan{ get; set; }

        /// <summary>
        /// Synchronization method. 0: full synchronization; 1: incremental synchronization.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public ulong? SyncMode{ get; set; }

        /// <summary>
        /// Webhook access address.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookUrl")]
        public string WebhookUrl{ get; set; }

        /// <summary>
        /// Webhook access token.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WebhookToken")]
        public string WebhookToken{ get; set; }

        /// <summary>
        /// TCR instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Password", this.Password);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "RegistryType", this.RegistryType);
            this.SetParamSimple(map, prefix + "NetType", this.NetType);
            this.SetParamSimple(map, prefix + "RegistryVersion", this.RegistryVersion);
            this.SetParamSimple(map, prefix + "RegistryRegion", this.RegistryRegion);
            this.SetParamSimple(map, prefix + "SpeedLimit", this.SpeedLimit);
            this.SetParamSimple(map, prefix + "Insecure", this.Insecure);
            this.SetParamArrayObj(map, prefix + "ConnDetectConfig.", this.ConnDetectConfig);
            this.SetParamSimple(map, prefix + "NeedScan", this.NeedScan);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "WebhookUrl", this.WebhookUrl);
            this.SetParamSimple(map, prefix + "WebhookToken", this.WebhookToken);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

