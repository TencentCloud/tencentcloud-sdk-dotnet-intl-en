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

namespace TencentCloud.Tcsas.V20250106.Models
{
    using System.Collections.Generic;

    public class DescribeMNGMAUMonthlyComparisonMetricCardRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start time in YYYYMMDD format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceMonth")]
        public long? SourceMonth{ get; set; }

        /// <summary>
        /// Data type. Valid values: 0: Non-production data; 1: Production data.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataType")]
        public long? DataType{ get; set; }

        /// <summary>
        /// Tenant ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// End time in YYYYMMDD format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetMonth")]
        public long? TargetMonth{ get; set; }

        /// <summary>
        /// Superapp ID prefixed with "app".
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApplicationId")]
        public string ApplicationId{ get; set; }

        /// <summary>
        /// Mini program appid. If not empty, results are filtered by mini program appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// Mini program team ID. If not empty, results are filtered by mini program team ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPTeamId")]
        public long? MNPTeamId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SourceMonth", this.SourceMonth);
            this.SetParamSimple(map, prefix + "DataType", this.DataType);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "TargetMonth", this.TargetMonth);
            this.SetParamSimple(map, prefix + "ApplicationId", this.ApplicationId);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "MNPTeamId", this.MNPTeamId);
        }
    }
}

