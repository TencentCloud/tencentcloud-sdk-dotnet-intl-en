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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class AnalysisAgentHealth : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Health status. Valid values: NEEDS_ACTION / IMPROVABLE / GOOD / UNCHECKED
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HealthStatus")]
        public string HealthStatus{ get; set; }

        /// <summary>
        /// The agent configuration or bound assets have changed after the check, and the result is outdated.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stale")]
        public bool? Stale{ get; set; }

        /// <summary>
        /// Number of BLOCKER-level conclusions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockerCount")]
        public long? BlockerCount{ get; set; }

        /// <summary>
        /// Number of SUGGESTION-level conclusions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SuggestionCount")]
        public long? SuggestionCount{ get; set; }

        /// <summary>
        /// Number of HINT-level conclusions
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HintCount")]
        public long? HintCount{ get; set; }

        /// <summary>
        /// Completion time of the last successful check, in milliseconds timestamp; 0 if no check has ever succeeded.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastCheckTime")]
        public string LastCheckTime{ get; set; }

        /// <summary>
        /// ID of the check in progress; An empty string indicates no check is in progress.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RunningCheckId")]
        public string RunningCheckId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "HealthStatus", this.HealthStatus);
            this.SetParamSimple(map, prefix + "Stale", this.Stale);
            this.SetParamSimple(map, prefix + "BlockerCount", this.BlockerCount);
            this.SetParamSimple(map, prefix + "SuggestionCount", this.SuggestionCount);
            this.SetParamSimple(map, prefix + "HintCount", this.HintCount);
            this.SetParamSimple(map, prefix + "LastCheckTime", this.LastCheckTime);
            this.SetParamSimple(map, prefix + "RunningCheckId", this.RunningCheckId);
        }
    }
}

