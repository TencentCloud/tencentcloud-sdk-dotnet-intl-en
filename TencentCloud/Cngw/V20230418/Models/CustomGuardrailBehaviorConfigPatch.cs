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

    public class CustomGuardrailBehaviorConfigPatch : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Detection direction. Valid values: input, output, and both.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// <p>Partial update: if this field is omitted, the original value is retained. If explicitly specified, it must meet the enum and conditional required constraints. Required. observe only observes records, while block performs blocking on hits or output replacement that meets the conditions. Default values are no longer automatically filled. Review exceptions are handled by FailureMode.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandleAction")]
        public string HandleAction{ get; set; }

        /// <summary>
        /// <p>Partial update: If this field is omitted, the original value is retained. If explicitly specified, it must meet the enum and conditional required constraints. Required integer, 50–5000 milliseconds. 0 is invalid and no longer represents the default value. The console initially displays 500, but API callers must still pass this parameter. This is the timeout for each review HTTP call, not the duration of the entire model generation or SSE connection.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeoutMs")]
        public long? TimeoutMs{ get; set; }

        /// <summary>
        /// <p>When errors occur in the review service or review relay, they are handled according to this policy. open allows the request, while closed blocks it.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FailureMode")]
        public string FailureMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "HandleAction", this.HandleAction);
            this.SetParamSimple(map, prefix + "TimeoutMs", this.TimeoutMs);
            this.SetParamSimple(map, prefix + "FailureMode", this.FailureMode);
        }
    }
}

