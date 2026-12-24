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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class DescribeAIGWCustomGuardrailHitsResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Total number of audit logs that match the time range and filter conditions, counted before pagination. It is no longer limited to a maximum of 1,000 entries. Abnormal log entries may fail to be parsed as Hits.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }

        /// <summary>
        /// <p>Audit records on the current page, in reverse chronological order. Multiple submissions of the same business request generate multiple records, so the number of records cannot be directly treated as the number of business requests.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Hits")]
        public CustomGuardrailHit[] Hits{ get; set; }

        /// <summary>
        /// <p>Compatibility field. The current paginated query returns false. Use Offset, Limit, and TotalCount for pagination. The limit of 1,000 entries applies only to export APIs.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Truncated")]
        public bool? Truncated{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamArrayObj(map, prefix + "Hits.", this.Hits);
            this.SetParamSimple(map, prefix + "Truncated", this.Truncated);
        }
    }
}

