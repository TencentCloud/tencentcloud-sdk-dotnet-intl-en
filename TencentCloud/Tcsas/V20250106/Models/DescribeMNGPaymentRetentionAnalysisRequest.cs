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

    public class DescribeMNGPaymentRetentionAnalysisRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start time in YYYYMMDD format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeBegin")]
        public long? TimeBegin{ get; set; }

        /// <summary>
        /// Mini program appid.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MNPId")]
        public string MNPId{ get; set; }

        /// <summary>
        /// Tenant ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }

        /// <summary>
        /// Data type. Valid values: 0: Non-production data; 1: Production data.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataType")]
        public long? DataType{ get; set; }

        /// <summary>
        /// End time in YYYYMMDD format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeEnd")]
        public long? TimeEnd{ get; set; }

        /// <summary>
        /// Platform type. Valid values: 0: All; 2: Android; 3: iOS.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Platform")]
        public long? Platform{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TimeBegin", this.TimeBegin);
            this.SetParamSimple(map, prefix + "MNPId", this.MNPId);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
            this.SetParamSimple(map, prefix + "DataType", this.DataType);
            this.SetParamSimple(map, prefix + "TimeEnd", this.TimeEnd);
            this.SetParamSimple(map, prefix + "Platform", this.Platform);
        }
    }
}

