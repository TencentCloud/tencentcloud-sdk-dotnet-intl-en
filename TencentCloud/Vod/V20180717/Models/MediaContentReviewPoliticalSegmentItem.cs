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

    public class MediaContentReviewPoliticalSegmentItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Offset time of the start of the suspect segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTimeOffset")]
        public float? StartTimeOffset{ get; set; }

        /// <summary>
        /// Offset time of the end of the suspect segment, in seconds.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTimeOffset")]
        public float? EndTimeOffset{ get; set; }

        /// <summary>
        /// Score of the suspect segment.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// Suggested result for the suspect segment involving inappropriate information. Valid values:
        /// <li>pass.</li>
        /// <li>review.</li>
        /// <li>block.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Name of the icon involving inappropriate information or violations.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// Result label for the suspect segment involving inappropriate information. Mapping between the LabelSet parameter in the audio/video moderation template [task control parameters for frames involving inappropriate information](https://www.tencentcloud.com/document/api/266/31773?from_cn_redirect=1#PoliticalImgReviewTemplateInfo) and the valid values of this parameter:
        /// violation_photo:
        /// <li>violation_photo: Violating icon.</li>
        /// politician:
        /// <li>nation_politician: National leader.</li>
        /// <li>province_politician: Provincial or ministerial leader.</li>
        /// <li>bureau_politician: Bureau-level leader.</li>
        /// <li>county_politician: County-level leader.</li>
        /// <li>rural_politician: Township-level leader.</li>
        /// <li>sensitive_politician: Person related to violations.</li>
        /// <li>foreign_politician: Foreign leader.</li>
        /// entertainment:
        /// <li>sensitive_entertainment: Entertainment celebrity related to violations.</li>
        /// sport:
        /// <li>sensitive_sport: Sports figure related to violations.</li>
        /// entrepreneur:
        /// <li>sensitive_entrepreneur: Business figure related to violations.</li>
        /// scholar:
        /// <li>sensitive_scholar: Education scholar related to violations.</li>
        /// celebrity:
        /// <li>sensitive_celebrity: Celebrity related to violations.</li>
        /// <li>historical_celebrity: Historical celebrity.</li>
        /// military:
        /// <li>sensitive_military: Person related to violations.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// URL of the suspicious image. (Images are not stored permanently.
        ///  The image will be deleted after PicUrlExpireTime.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Url")]
        public string Url{ get; set; }

        /// <summary>
        /// Coordinates of the area where inappropriate information or violation icons appear, in pixels. [x1, y1, x2, y2] represents the coordinates of the upper-left corner and lower-right corner.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AreaCoordSet")]
        public long?[] AreaCoordSet{ get; set; }

        /// <summary>
        /// This field is deprecated. Use PicUrlExpireTime instead.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PicUrlExpireTimeStamp")]
        [System.Obsolete]
        public long? PicUrlExpireTimeStamp{ get; set; }

        /// <summary>
        /// Expiration time of the suspicious image URL, in [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PicUrlExpireTime")]
        public string PicUrlExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartTimeOffset", this.StartTimeOffset);
            this.SetParamSimple(map, prefix + "EndTimeOffset", this.EndTimeOffset);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Url", this.Url);
            this.SetParamArraySimple(map, prefix + "AreaCoordSet.", this.AreaCoordSet);
            this.SetParamSimple(map, prefix + "PicUrlExpireTimeStamp", this.PicUrlExpireTimeStamp);
            this.SetParamSimple(map, prefix + "PicUrlExpireTime", this.PicUrlExpireTime);
        }
    }
}

