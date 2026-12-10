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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class PoliticalAsrReviewTemplateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task switch for ASR-based recognition involving inappropriate information. Available values:
        /// <li>ON: enable the ASR-based recognition task involving inappropriate information;</li>
        /// <li>OFF: Disable the task involving ASR-based recognition of inappropriate information.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Switch")]
        public string Switch{ get; set; }

        /// <summary>
        /// Threshold score for determining whether manual review is required for violations. When the audio/video moderation score reaches or exceeds this threshold, manual review is deemed necessary. If not specified, it defaults to 75 points. Value range: 0–100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewConfidence")]
        public long? ReviewConfidence{ get; set; }

        /// <summary>
        /// Threshold score for determining suspected violations. When the audio/video moderation score reaches or exceeds this threshold, it is considered a suspected violation. If not specified, it defaults to 100 points. Value range: 0–100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BlockConfidence")]
        public long? BlockConfidence{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Switch", this.Switch);
            this.SetParamSimple(map, prefix + "ReviewConfidence", this.ReviewConfidence);
            this.SetParamSimple(map, prefix + "BlockConfidence", this.BlockConfidence);
        }
    }
}

