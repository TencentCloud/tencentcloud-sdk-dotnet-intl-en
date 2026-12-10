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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class LiveStreamAiReviewVoicePornResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Start PTS time of a suspected segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartPtsTime")]
        public float? StartPtsTime{ get; set; }

        /// <summary>
        /// End PTS time of a suspected segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPtsTime")]
        public float? EndPtsTime{ get; set; }

        /// <summary>
        /// Porn score of the suspected segment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// Porn detection result suggestion for the suspected segment. Value range:
        /// <li>pass</li>
        /// <li>review</li>
        /// <li>block</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Porn information detection result tag. Value range:
        /// <li>sexual_moan: moan.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartPtsTime", this.StartPtsTime);
            this.SetParamSimple(map, prefix + "EndPtsTime", this.EndPtsTime);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Label", this.Label);
        }
    }
}

