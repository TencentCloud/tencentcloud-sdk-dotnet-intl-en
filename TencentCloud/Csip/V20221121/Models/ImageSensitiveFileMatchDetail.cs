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

    public class ImageSensitiveFileMatchDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Line number where the risk starts.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartLine")]
        public ulong? StartLine{ get; set; }

        /// <summary>
        /// <p>Line number where the risk ends.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndLine")]
        public ulong? EndLine{ get; set; }

        /// <summary>
        /// <p>Desensitized risk information.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MatchData")]
        public string MatchData{ get; set; }

        /// <summary>
        /// <p>id of the hit rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleId")]
        public string RuleId{ get; set; }

        /// <summary>
        /// <p>Name of the hit rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleName")]
        public string RuleName{ get; set; }

        /// <summary>
        /// <p>Category of the hit rule.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Category")]
        public string Category{ get; set; }

        /// <summary>
        /// <p>Rule description.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>Risk remediation suggestion.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FixSuggestion")]
        public string FixSuggestion{ get; set; }

        /// <summary>
        /// <p>Risk level.</p><p>Valid values:</p><ul><li>LOW: low risk</li><li>MEDIUM: medium risk</li><li>HIGH: high risk</li><li>CRITICAL: critical risk</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartLine", this.StartLine);
            this.SetParamSimple(map, prefix + "EndLine", this.EndLine);
            this.SetParamSimple(map, prefix + "MatchData", this.MatchData);
            this.SetParamSimple(map, prefix + "RuleId", this.RuleId);
            this.SetParamSimple(map, prefix + "RuleName", this.RuleName);
            this.SetParamSimple(map, prefix + "Category", this.Category);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "FixSuggestion", this.FixSuggestion);
            this.SetParamSimple(map, prefix + "Level", this.Level);
        }
    }
}

