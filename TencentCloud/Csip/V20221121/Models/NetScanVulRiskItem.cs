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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class NetScanVulRiskItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Asset type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>Instance ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>Instance name.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>First discovery time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstFindTime")]
        public string FirstFindTime{ get; set; }

        /// <summary>
        /// <p>Last discovery time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastFindTime")]
        public string LastFindTime{ get; set; }

        /// <summary>
        /// <p>Cloud account</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// <p>appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Appid")]
        public ulong? Appid{ get; set; }

        /// <summary>
        /// <p>Processing status</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>Vulnerability name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// <p>Vulnerability URL</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulUrl")]
        public string VulUrl{ get; set; }

        /// <summary>
        /// <p>AI analysis</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AIJudge")]
        public string AIJudge{ get; set; }

        /// <summary>
        /// <p>Vulnerability details</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulDetail")]
        public string VulDetail{ get; set; }

        /// <summary>
        /// <p>Risk level.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// <p>Risk ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskId")]
        public string RiskId{ get; set; }

        /// <summary>
        /// <p>EM risk ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmRiskId")]
        public ulong? EmRiskId{ get; set; }

        /// <summary>
        /// <p>Host information, IP or domain name</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Host")]
        public string Host{ get; set; }

        /// <summary>
        /// <p>Port</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// <p>Cloud vendor</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>Asset type icon</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetTypeIconURL")]
        public string AssetTypeIconURL{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "FirstFindTime", this.FirstFindTime);
            this.SetParamSimple(map, prefix + "LastFindTime", this.LastFindTime);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Appid", this.Appid);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "VulUrl", this.VulUrl);
            this.SetParamSimple(map, prefix + "AIJudge", this.AIJudge);
            this.SetParamSimple(map, prefix + "VulDetail", this.VulDetail);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "RiskId", this.RiskId);
            this.SetParamSimple(map, prefix + "EmRiskId", this.EmRiskId);
            this.SetParamSimple(map, prefix + "Host", this.Host);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "AssetTypeIconURL", this.AssetTypeIconURL);
        }
    }
}

