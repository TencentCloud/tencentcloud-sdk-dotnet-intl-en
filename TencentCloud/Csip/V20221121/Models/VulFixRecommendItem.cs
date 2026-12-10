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

    public class VulFixRecommendItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Vulnerability ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public long? VulId{ get; set; }

        /// <summary>
        /// Vulnerability name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulName")]
        public string VulName{ get; set; }

        /// <summary>
        /// CVE ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CveId")]
        public string CveId{ get; set; }

        /// <summary>
        /// Indicates whether it is the current vulnerability to be fixed.
        /// When true, the frontend displays the "current vulnerability" label, and this row cannot be deselected
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsCurrent")]
        public bool? IsCurrent{ get; set; }

        /// <summary>
        /// Number of affected hosts, intersected with the request parameter InstanceIds
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedHostCount")]
        public long? AffectedHostCount{ get; set; }

        /// <summary>
        /// Number of affected components, limited to the component scope of the current vulnerability
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectedComponentCount")]
        public long? AffectedComponentCount{ get; set; }

        /// <summary>
        /// List of affected host instance IDs, intersected with the request parameter InstanceIds. It can be directly used as the fix asset scope for this vulnerability when calling CreateVulFixTask
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// List of affected component names, limited to the component scope of the current vulnerability
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Components")]
        public string[] Components{ get; set; }

        /// <summary>
        /// Indicates whether a system restart is required after the fix
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedReboot")]
        public bool? NeedReboot{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VulId", this.VulId);
            this.SetParamSimple(map, prefix + "VulName", this.VulName);
            this.SetParamSimple(map, prefix + "CveId", this.CveId);
            this.SetParamSimple(map, prefix + "IsCurrent", this.IsCurrent);
            this.SetParamSimple(map, prefix + "AffectedHostCount", this.AffectedHostCount);
            this.SetParamSimple(map, prefix + "AffectedComponentCount", this.AffectedComponentCount);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "Components.", this.Components);
            this.SetParamSimple(map, prefix + "NeedReboot", this.NeedReboot);
        }
    }
}

