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

    public class UpdateAssetImageRegistryRegistryDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Repository name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Username
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// Password
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }

        /// <summary>
        /// Repository URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Repository type, which can be `harbor`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string RegistryType{ get; set; }

        /// <summary>
        /// Network type, which can be `public` (public network).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetType")]
        public string NetType{ get; set; }

        /// <summary>
        /// Repository version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryVersion")]
        public string RegistryVersion{ get; set; }

        /// <summary>
        /// Region. Default value: `default`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryRegion")]
        public string RegistryRegion{ get; set; }

        /// <summary>
        /// Speed limit
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeedLimit")]
        public long? SpeedLimit{ get; set; }

        /// <summary>
        /// Valid values: `0` (secure mode with certificate verification, which is the default value); `1` (unsecure mode that skips certificate verification).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Insecure")]
        public ulong? Insecure{ get; set; }

        /// <summary>
        /// 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConnDetectConfig")]
        public ConnDetectConfig[] ConnDetectConfig{ get; set; }

        /// <summary>
        /// Repository unique id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryId")]
        public long? RegistryId{ get; set; }

        /// <summary>
        /// Synchronization method. 0: full synchronization; 1: incremental synchronization.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public ulong? SyncMode{ get; set; }

        /// <summary>
        /// Whether to perform authorization and scanning automatically. This parameter is valid for incremental synchronization, which involves all new images.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedScan")]
        public bool? NeedScan{ get; set; }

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
            this.SetParamSimple(map, prefix + "RegistryId", this.RegistryId);
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamSimple(map, prefix + "NeedScan", this.NeedScan);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
        }
    }
}

