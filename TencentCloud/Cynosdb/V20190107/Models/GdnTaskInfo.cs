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

namespace TencentCloud.Cynosdb.V20190107.Models
{
    using System.Collections.Generic;

    public class GdnTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Global database unique ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GdnId")]
        public string GdnId{ get; set; }

        /// <summary>
        /// Unique alias of the global database
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GdnName")]
        public string GdnName{ get; set; }

        /// <summary>
        /// Primary cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryClusterId")]
        public string PrimaryClusterId{ get; set; }

        /// <summary>
        /// Region of the primary cluster
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrimaryClusterRegion")]
        public string PrimaryClusterRegion{ get; set; }

        /// <summary>
        /// From the cluster region
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyClusterRegion")]
        public string StandbyClusterRegion{ get; set; }

        /// <summary>
        /// Slave cluster ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyClusterId")]
        public string StandbyClusterId{ get; set; }

        /// <summary>
        /// From the cluster name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StandbyClusterName")]
        public string StandbyClusterName{ get; set; }

        /// <summary>
        /// Whether a forced switchover has been performed
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceSwitchGdn")]
        public string ForceSwitchGdn{ get; set; }

        /// <summary>
        /// code
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code")]
        public long? Code{ get; set; }

        /// <summary>
        /// Prompt message
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Whether forced switchover is supported
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSupportForce")]
        public string IsSupportForce{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GdnId", this.GdnId);
            this.SetParamSimple(map, prefix + "GdnName", this.GdnName);
            this.SetParamSimple(map, prefix + "PrimaryClusterId", this.PrimaryClusterId);
            this.SetParamSimple(map, prefix + "PrimaryClusterRegion", this.PrimaryClusterRegion);
            this.SetParamSimple(map, prefix + "StandbyClusterRegion", this.StandbyClusterRegion);
            this.SetParamSimple(map, prefix + "StandbyClusterId", this.StandbyClusterId);
            this.SetParamSimple(map, prefix + "StandbyClusterName", this.StandbyClusterName);
            this.SetParamSimple(map, prefix + "ForceSwitchGdn", this.ForceSwitchGdn);
            this.SetParamSimple(map, prefix + "Code", this.Code);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "IsSupportForce", this.IsSupportForce);
        }
    }
}

