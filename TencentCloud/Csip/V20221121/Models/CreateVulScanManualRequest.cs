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

    public class CreateVulScanManualRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Timeout period (seconds)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Timeout")]
        public ulong? Timeout{ get; set; }

        /// <summary>
        /// <p>Asset scope (0 - all assets, 1 - custom asset, 2 - remove asset, 3 - automatic asset match)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetRange")]
        public long? AssetRange{ get; set; }

        /// <summary>
        /// <p>Scan mode (VersionCompare: version comparison, POC: POC detection, VersionComparePOC: version comparison + POC detection)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string[] Method{ get; set; }

        /// <summary>
        /// <p>Group account member id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }

        /// <summary>
        /// <p>Vulnerability id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulId")]
        public ulong?[] VulId{ get; set; }

        /// <summary>
        /// <p>kb No.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KbNo")]
        public string[] KbNo{ get; set; }

        /// <summary>
        /// <p>Vulnerability scan type</p><p>Enumeration values:</p><ul><li>LINUX: Linux software vulnerability</li><li>WINDOWS: Windows system patch</li><li>WEB_CMS: Web-CMS vulnerability</li><li>APPLICATION: Application vulnerability</li><li>EMERGENCY: Emergency vulnerability</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VulCategory")]
        public string[] VulCategory{ get; set; }

        /// <summary>
        /// <p>Vulnerability level (INVALID: invalid, INFO: notification, LOW: low risk, MEDIUM: medium risk, HIGH: high risk, CRITICAL: critical)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string[] Level{ get; set; }

        /// <summary>
        /// <p>Asset list (Quuid list)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetList")]
        public string[] AssetList{ get; set; }

        /// <summary>
        /// <p>Tag id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public ulong?[] TagIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Timeout", this.Timeout);
            this.SetParamSimple(map, prefix + "AssetRange", this.AssetRange);
            this.SetParamArraySimple(map, prefix + "Method.", this.Method);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
            this.SetParamArraySimple(map, prefix + "VulId.", this.VulId);
            this.SetParamArraySimple(map, prefix + "KbNo.", this.KbNo);
            this.SetParamArraySimple(map, prefix + "VulCategory.", this.VulCategory);
            this.SetParamArraySimple(map, prefix + "Level.", this.Level);
            this.SetParamArraySimple(map, prefix + "AssetList.", this.AssetList);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
        }
    }
}

