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

    public class VULRiskAdvanceCFGList : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Risk ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskId")]
        public string RiskId{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULName")]
        public string VULName{ get; set; }

        /// <summary>
        /// Risk level. low: low risk. high: high risk. middle: medium risk. info: notification. extreme: critical.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RiskLevel")]
        public string RiskLevel{ get; set; }

        /// <summary>
        /// Recognition source
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckFrom")]
        public string CheckFrom{ get; set; }

        /// <summary>
        /// Enable/Disable. 1-Enable; 0-Disable.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public long? Enable{ get; set; }

        /// <summary>
        /// Risk type
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULType")]
        public string VULType{ get; set; }

        /// <summary>
        /// Affected version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImpactVersion")]
        public string ImpactVersion{ get; set; }

        /// <summary>
        /// CVE
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVE")]
        public string CVE{ get; set; }

        /// <summary>
        /// Vulnerability tag
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULTag")]
        public string[] VULTag{ get; set; }

        /// <summary>
        /// Repair method
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixMethod")]
        public string[] FixMethod{ get; set; }

        /// <summary>
        /// Disclosure time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReleaseTime")]
        public string ReleaseTime{ get; set; }

        /// <summary>
        /// Emergency Vulnerability Type. 1-Emergency Vulnerability; 0-Non-emergency Vulnerability.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EMGCVulType")]
        public long? EMGCVulType{ get; set; }

        /// <summary>
        /// Vulnerability description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VULDescribe")]
        public string VULDescribe{ get; set; }

        /// <summary>
        /// Affected component
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImpactComponent")]
        public string ImpactComponent{ get; set; }

        /// <summary>
        /// Vulnerability Payload
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Payload")]
        public string Payload{ get; set; }

        /// <summary>
        /// Technical reference
        /// </summary>
        [Newtonsoft.Json.JsonProperty("References")]
        public string References{ get; set; }

        /// <summary>
        /// CVSS Score
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CVSS")]
        public string CVSS{ get; set; }

        /// <summary>
        /// Attack level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackHeat")]
        public string AttackHeat{ get; set; }

        /// <summary>
        /// Security product support status
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceSupport")]
        public ServiceSupport[] ServiceSupport{ get; set; }

        /// <summary>
        /// Latest detection time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecentScanTime")]
        public string RecentScanTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RiskId", this.RiskId);
            this.SetParamSimple(map, prefix + "VULName", this.VULName);
            this.SetParamSimple(map, prefix + "RiskLevel", this.RiskLevel);
            this.SetParamSimple(map, prefix + "CheckFrom", this.CheckFrom);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "VULType", this.VULType);
            this.SetParamSimple(map, prefix + "ImpactVersion", this.ImpactVersion);
            this.SetParamSimple(map, prefix + "CVE", this.CVE);
            this.SetParamArraySimple(map, prefix + "VULTag.", this.VULTag);
            this.SetParamArraySimple(map, prefix + "FixMethod.", this.FixMethod);
            this.SetParamSimple(map, prefix + "ReleaseTime", this.ReleaseTime);
            this.SetParamSimple(map, prefix + "EMGCVulType", this.EMGCVulType);
            this.SetParamSimple(map, prefix + "VULDescribe", this.VULDescribe);
            this.SetParamSimple(map, prefix + "ImpactComponent", this.ImpactComponent);
            this.SetParamSimple(map, prefix + "Payload", this.Payload);
            this.SetParamSimple(map, prefix + "References", this.References);
            this.SetParamSimple(map, prefix + "CVSS", this.CVSS);
            this.SetParamSimple(map, prefix + "AttackHeat", this.AttackHeat);
            this.SetParamArrayObj(map, prefix + "ServiceSupport.", this.ServiceSupport);
            this.SetParamSimple(map, prefix + "RecentScanTime", this.RecentScanTime);
        }
    }
}

