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

namespace TencentCloud.Cwp.V20180228.Models
{
    using System.Collections.Generic;

    public class VulDetailInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Vulnerability ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong? VulId{ get; set; }

        /// <summary>
        /// Vulnerability level
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public ulong? Level{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// CVE ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveId")]
        public string CveId{ get; set; }

        /// <summary>
        /// 1: web-cms vulnerabilities; 2: application vulnerabilities; 4: Linux software vulnerabilities; 5: Windows system vulnerabilities; 0: emergency vulnerabilities
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public ulong? VulCategory{ get; set; }

        /// <summary>
        /// Vulnerability description
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Descript")]
        public string Descript{ get; set; }

        /// <summary>
        /// Fixing suggestion
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fix")]
        public string Fix{ get; set; }

        /// <summary>
        /// Reference link
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reference")]
        public string Reference{ get; set; }

        /// <summary>
        /// CVSS score
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CvssScore")]
        public float? CvssScore{ get; set; }

        /// <summary>
        /// CVSS details
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cvss")]
        public string Cvss{ get; set; }

        /// <summary>
        /// Release time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublishTime")]
        public string PublishTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "VulCategory", this.VulCategory);
            this.SetParamSimple(map, prefix + "Descript", this.Descript);
            this.SetParamSimple(map, prefix + "Fix", this.Fix);
            this.SetParamSimple(map, prefix + "Reference", this.Reference);
            this.SetParamSimple(map, prefix + "CvssScore", this.CvssScore);
            this.SetParamSimple(map, prefix + "Cvss", this.Cvss);
            this.SetParamSimple(map, prefix + "PublishTime", this.PublishTime);
        }
    }
}

