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

    public class AiReviewPoliticalTaskOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Score for videos involving inappropriate information. The score ranges from 0 to 100.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// Suggestion for results involving inappropriate information. Valid values:
        /// <li>pass.</li>
        /// <li>review.</li>
        /// <li>block.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Result label for videos involving inappropriate information. Mapping between the LabelSet parameter in the audio/video moderation template [political image moderation task control parameters](https://www.tencentcloud.com/document/api/266/31773?from_cn_redirect=1#PoliticalImgReviewTemplateInfo) and the valid values of this parameter:
        /// violation_photo:
        /// <li>violation_photo: Violation icon.</li>
        /// Others (politician/entertainment/sport/entrepreneur/scholar/celebrity/military):
        /// <li>politician: Related person.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// List of video segments suspected of involving inappropriate information.
        /// <font color=red>Note</font>: This list displays only the first 100 elements at most. To get the complete result, obtain it from the file corresponding to SegmentSetFileUrl.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSet")]
        public MediaContentReviewPoliticalSegmentItem[] SegmentSet{ get; set; }

        /// <summary>
        /// URL of the file containing the list of video segments suspected of involving inappropriate information. The file content is in JSON format, and its data structure is the same as the SegmentSet field. (The file will not be stored permanently and will be deleted after the time specified by SegmentSetFileUrlExpireTime.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSetFileUrl")]
        public string SegmentSetFileUrl{ get; set; }

        /// <summary>
        /// Expiration time of the URL of the file containing the list of video segments suspected of involving inappropriate information, in [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSetFileUrlExpireTime")]
        public string SegmentSetFileUrlExpireTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamArrayObj(map, prefix + "SegmentSet.", this.SegmentSet);
            this.SetParamSimple(map, prefix + "SegmentSetFileUrl", this.SegmentSetFileUrl);
            this.SetParamSimple(map, prefix + "SegmentSetFileUrlExpireTime", this.SegmentSetFileUrlExpireTime);
        }
    }
}

