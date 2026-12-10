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

    public class VULViewVULRisk : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Port.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// Affect assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NoHandleCount")]
        public long? NoHandleCount{ get; set; }

        /// <summary>
        /// Risk level. low: low risk, high: high risk, middle: medium risk, info: notification, extreme: critical.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

        /// <summary>
        /// Component
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Component")]
        public string Component{ get; set; }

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
        /// Number of Affected Assets
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectAssetCount")]
        public ulong? AffectAssetCount{ get; set; }

        /// <summary>
        /// Risk ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public string Id{ get; set; }

        /// <summary>
        /// Scan Source. See API Return Enumeration Type for details.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("From")]
        public string From{ get; set; }

        /// <summary>
        /// Front-end Index
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Index")]
        public string Index{ get; set; }

        /// <summary>
        /// Vulnerability type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULType")]
        public string VULType{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULName")]
        public string VULName{ get; set; }

        /// <summary>
        /// cve
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVE")]
        public string CVE{ get; set; }

        /// <summary>
        /// Description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Describe")]
        public string Describe{ get; set; }

        /// <summary>
        /// Vulnerability Payload
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payload")]
        public string Payload{ get; set; }

        /// <summary>
        /// Vulnerability Impact Component
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppName")]
        public string AppName{ get; set; }

        /// <summary>
        /// Technical reference
        /// </summary>
        [Newtonsoft.Json.JsonProperty("References")]
        public string References{ get; set; }

        /// <summary>
        /// Affected versions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppVersion")]
        public string AppVersion{ get; set; }

        /// <summary>
        /// Risk Points
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULURL")]
        public string VULURL{ get; set; }

        /// <summary>
        /// User Nickname
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Nick")]
        public string Nick{ get; set; }

        /// <summary>
        /// User appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// User UIN
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }

        /// <summary>
        /// Fixing suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fix")]
        public string Fix{ get; set; }

        /// <summary>
        /// Emergency Vulnerability Type. 1-Emergency Vulnerability; 0-Non-emergency Vulnerability.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EMGCVulType")]
        public long? EMGCVulType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "NoHandleCount", this.NoHandleCount);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Component", this.Component);
            this.SetParamSimple(map, prefix + "RecentTime", this.RecentTime);
            this.SetParamSimple(map, prefix + "FirstTime", this.FirstTime);
            this.SetParamSimple(map, prefix + "AffectAssetCount", this.AffectAssetCount);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "From", this.From);
            this.SetParamSimple(map, prefix + "Index", this.Index);
            this.SetParamSimple(map, prefix + "VULType", this.VULType);
            this.SetParamSimple(map, prefix + "VULName", this.VULName);
            this.SetParamSimple(map, prefix + "CVE", this.CVE);
            this.SetParamSimple(map, prefix + "Describe", this.Describe);
            this.SetParamSimple(map, prefix + "Payload", this.Payload);
            this.SetParamSimple(map, prefix + "AppName", this.AppName);
            this.SetParamSimple(map, prefix + "References", this.References);
            this.SetParamSimple(map, prefix + "AppVersion", this.AppVersion);
            this.SetParamSimple(map, prefix + "VULURL", this.VULURL);
            this.SetParamSimple(map, prefix + "Nick", this.Nick);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
            this.SetParamSimple(map, prefix + "Fix", this.Fix);
            this.SetParamSimple(map, prefix + "EMGCVulType", this.EMGCVulType);
        }
    }
}

