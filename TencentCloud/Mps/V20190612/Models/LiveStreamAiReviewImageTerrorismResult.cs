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

    public class LiveStreamAiReviewImageTerrorismResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Starting PTS time of a suspected segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartPtsTime")]
        public float? StartPtsTime{ get; set; }

        /// <summary>
        /// End PTS time of a suspected segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPtsTime")]
        public float? EndPtsTime{ get; set; }

        /// <summary>
        /// Sensitivity score of the suspected segment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// Suspected segment sensitive result suggestion. Value range:
        /// <li>pass</li>
        /// <li>review</li>
        /// <li>block</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Sensitive result tag of the video. Value range:
        /// <li>guns: weapons and firearms.</li>
        /// <li>crowd: crowd gathering.</li>
        /// <li>police: police force.</li>
        /// <li>bloody: graphic violence.</li>
        /// <li>banners: sensitive flags.</li>
        /// <li>militant: militants.</li>
        /// <li>explosion: explosions and fires.</li>
        /// <li>terrorists: sensitive persons.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// Suspected image URL (images are not retained permanently and will be deleted upon reaching
        /// Images will be deleted after the PicUrlExpireTime time point).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Expiration time of the suspected image URL, using the [ISO date format](https://www.tencentcloud.com/document/product/862/37710?from_cn_redirect=1#52).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PicUrlExpireTime")]
        public string PicUrlExpireTime{ get; set; }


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
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamSimple(map, prefix + "PicUrlExpireTime", this.PicUrlExpireTime);
        }
    }
}

