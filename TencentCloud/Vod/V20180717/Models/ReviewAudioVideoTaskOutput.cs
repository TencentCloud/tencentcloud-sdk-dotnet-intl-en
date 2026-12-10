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

    public class ReviewAudioVideoTaskOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Result suggestion for audio/video content moderation. Value range:
        /// <li>pass: It is recommended to pass.</li>
        /// <li>review: suggest re-examination;</li>
        /// <li>block: suggest banning.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// Valid when Suggestion is review or block. Indicates the most likely rule violation tag of the audio and video. Value range:
        /// <li>Porn: pornography;</li>
        /// <li>Terror: violence.</li>
        /// <li>Polity: inappropriate information;</li>
        /// <li>Ad: advertisement;</li>
        /// <li>Illegal: illegal;</li>
        /// <li>Abuse: abusive language;</li>
        /// <li>Moan: panting.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// Valid when Suggestion is review or block. It indicates the most likely prohibited forms of audio and video. Value range:
        /// <li>Image: people or icons in the image;</li>
        /// <li>OCR: text in the frame;</li>
        /// <li>ASR: text in speech.</li>
        /// <li>Voice: sound.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Form")]
        public string Form{ get; set; }

        /// <summary>
        /// List of video clips suspected of containing violation information.
        /// <font color=red>Note</font>: This list can only display up to the first 10 elements. To obtain the complete result, get it from the file corresponding to SegmentSetFileUrl.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSet")]
        public ReviewAudioVideoSegmentItem[] SegmentSet{ get; set; }

        /// <summary>
        /// URL of video clip list file involved in suspicion of violation information. The file content is in JSON format, and its data structure is consistent with the SegmentSet fields. (The file will not be retained permanently. It will be deleted after reaching the SegmentSetFileUrlExpireTime time point.)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSetFileUrl")]
        public string SegmentSetFileUrl{ get; set; }

        /// <summary>
        /// Expiration time of the URL of the list of video clips suspected of involving violation information, in [ISO date format](https://www.tencentcloud.com/document/product/266/11732?from_cn_redirect=1#I).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSetFileUrlExpireTime")]
        public string SegmentSetFileUrlExpireTime{ get; set; }

        /// <summary>
        /// Cover review result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CoverReviewResult")]
        public ReviewImageResult CoverReviewResult{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Form", this.Form);
            this.SetParamArrayObj(map, prefix + "SegmentSet.", this.SegmentSet);
            this.SetParamSimple(map, prefix + "SegmentSetFileUrl", this.SegmentSetFileUrl);
            this.SetParamSimple(map, prefix + "SegmentSetFileUrlExpireTime", this.SegmentSetFileUrlExpireTime);
            this.SetParamObj(map, prefix + "CoverReviewResult.", this.CoverReviewResult);
        }
    }
}

