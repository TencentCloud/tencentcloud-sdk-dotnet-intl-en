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

    public class UpdateImageRegistryTimingScanTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Scheduled scan cycle
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanPeriod")]
        public ulong? ScanPeriod{ get; set; }

        /// <summary>
        /// Scheduled scan switch
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// The time for scheduled scan
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanTime")]
        public string ScanTime{ get; set; }

        /// <summary>
        /// Array of Trojan horse types to scan
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanType")]
        public string[] ScanType{ get; set; }

        /// <summary>
        /// Scan image
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Images")]
        public ImageInfo[] Images{ get; set; }

        /// <summary>
        /// Whether to scan all
        /// </summary>
        [Newtonsoft.Json.JsonProperty("All")]
        [System.Obsolete]
        public bool? All{ get; set; }

        /// <summary>
        /// Scan Image ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong?[] Id{ get; set; }

        /// <summary>
        /// Whether to Scan the Latest Version
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Latest")]
        public bool? Latest{ get; set; }

        /// <summary>
        /// Whether There Are Running Containers
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerRunning")]
        public bool? ContainerRunning{ get; set; }

        /// <summary>
        /// Scan end time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanEndTime")]
        public string ScanEndTime{ get; set; }

        /// <summary>
        /// Scan Scope. 0: All Images; 1: Custom Images; 2: Recommended Scan Images
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanScope")]
        public ulong? ScanScope{ get; set; }

        /// <summary>
        /// Repository Type: tcr, ccr, harbor
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegistryType")]
        public string[] RegistryType{ get; set; }

        /// <summary>
        /// Namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string[] Namespace{ get; set; }

        /// <summary>
        /// IDs of excluded image assets.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeImageAssetIds")]
        public ulong?[] ExcludeImageAssetIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ScanPeriod", this.ScanPeriod);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "ScanTime", this.ScanTime);
            this.SetParamArraySimple(map, prefix + "ScanType.", this.ScanType);
            this.SetParamArrayObj(map, prefix + "Images.", this.Images);
            this.SetParamSimple(map, prefix + "All", this.All);
            this.SetParamArraySimple(map, prefix + "Id.", this.Id);
            this.SetParamSimple(map, prefix + "Latest", this.Latest);
            this.SetParamSimple(map, prefix + "ContainerRunning", this.ContainerRunning);
            this.SetParamSimple(map, prefix + "ScanEndTime", this.ScanEndTime);
            this.SetParamSimple(map, prefix + "ScanScope", this.ScanScope);
            this.SetParamArraySimple(map, prefix + "RegistryType.", this.RegistryType);
            this.SetParamArraySimple(map, prefix + "Namespace.", this.Namespace);
            this.SetParamArraySimple(map, prefix + "ExcludeImageAssetIds.", this.ExcludeImageAssetIds);
        }
    }
}

