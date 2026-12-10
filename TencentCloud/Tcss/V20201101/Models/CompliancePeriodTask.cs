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

    public class CompliancePeriodTask : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Scheduled task ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodTaskId")]
        public ulong? PeriodTaskId{ get; set; }

        /// <summary>
        /// Asset type
        /// `ASSET_CONTAINER`: Container.
        /// `ASSET_IMAGE`: Image.
        /// `ASSET_HOST`: Server.
        /// `ASSET_K8S`: K8s asset.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// Last trigger time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastTriggerTime")]
        public string LastTriggerTime{ get; set; }

        /// <summary>
        /// Total number of check items
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalPolicyItemCount")]
        public ulong? TotalPolicyItemCount{ get; set; }

        /// <summary>
        /// Cycle settings
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PeriodRule")]
        public CompliancePeriodTaskRule PeriodRule{ get; set; }

        /// <summary>
        /// List of compliance standards
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BenchmarkStandardSet")]
        public ComplianceBenchmarkStandard[] BenchmarkStandardSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PeriodTaskId", this.PeriodTaskId);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "LastTriggerTime", this.LastTriggerTime);
            this.SetParamSimple(map, prefix + "TotalPolicyItemCount", this.TotalPolicyItemCount);
            this.SetParamObj(map, prefix + "PeriodRule.", this.PeriodRule);
            this.SetParamArrayObj(map, prefix + "BenchmarkStandardSet.", this.BenchmarkStandardSet);
        }
    }
}

