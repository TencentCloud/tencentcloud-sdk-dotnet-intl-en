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

    public class AssetViewPortRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public ulong? Port{ get; set; }

        /// <summary>
        /// Affect assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectAsset")]
        public string AffectAsset{ get; set; }

        /// <summary>
        /// Risk level. low: low risk. high: high risk. middle: medium risk. info: notification. extreme: critical.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// Asset type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// Protocol
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// Component
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Component")]
        public string Component{ get; set; }

        /// <summary>
        /// Service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public string Service{ get; set; }

        /// <summary>
        /// Latest Recognition Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentTime")]
        public string RecentTime{ get; set; }

        /// <summary>
        /// First Recognition Time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FirstTime")]
        public string FirstTime{ get; set; }

        /// <summary>
        /// Disposal Suggestions. 0: Maintain Status Quo; 1: Restrict Access; 2: Block Port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public ulong? Suggestion{ get; set; }

        /// <summary>
        /// Status. 0-Unprocessed; 1-Disposed; 2-Ignored; 3-Defended by Cloud Firewall.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// Risk ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Front-end Index
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public string Index{ get; set; }

        /// <summary>
        /// Instance ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// Instance name.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// User appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// User Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// User UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Recognition Source. See Enumeration Return for details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public string From{ get; set; }

        /// <summary>
        /// Service judgment. high_risk_service: high-risk service. web_service: web service. other_service: other service.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceJudge")]
        public string ServiceJudge{ get; set; }

        /// <summary>
        /// Status. 0: unprocessed; 1: processed; 2: ignored; 3: defended by Cloud Firewall; 4: no action is required.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XspmStatus")]
        public ulong? XspmStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "AffectAsset", this.AffectAsset);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "Component", this.Component);
            this.SetParamSimple(map, prefix + "Service", this.Service);
            this.SetParamSimple(map, prefix + "RecentTime", this.RecentTime);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "ServiceJudge", this.ServiceJudge);
            this.SetParamSimple(map, prefix + "XspmStatus", this.XspmStatus);
        }
    }
}

