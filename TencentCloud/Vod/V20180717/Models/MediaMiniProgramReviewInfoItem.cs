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

    public class MediaMiniProgramReviewInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Template ID. The transcoding template ID corresponding to the video released in the mini program. 0 indicates the original video.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Definition")]
        public long? Definition{ get; set; }

        /// <summary>
        /// Video metadata.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MetaData")]
        public MediaMetaData MetaData{ get; set; }

        /// <summary>
        /// Video playback address for Mini Program Audio and Video review.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Mini program video publishing status:
        /// <li>Pass: Succeeded.</li>
        /// <li>Rejected: failed.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewResult")]
        public string ReviewResult{ get; set; }

        /// <summary>
        /// Mini Program Audio and Video review element.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReviewSummary")]
        public MediaMiniProgramReviewElem[] ReviewSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Definition", this.Definition);
            this.SetParamObj(map, prefix + "MetaData.", this.MetaData);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "ReviewResult", this.ReviewResult);
            this.SetParamArrayObj(map, prefix + "ReviewSummary.", this.ReviewSummary);
        }
    }
}

