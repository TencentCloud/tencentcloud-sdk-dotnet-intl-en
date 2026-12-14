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

    public class AiContentReviewResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type. Valid values:
        /// <li>Porn: Detects whether the image contains offensive information.</li>
        /// <li>Terrorism: Detects whether the image contains unsafe information.</li>
        /// <li>Political: Detects whether the image contains inappropriate information.</li>
        /// <li>Porn.Asr: Detects whether the Asr text (text in the audio) contains offensive information.</li>
        /// <li>Porn.Ocr: Detects whether the Ocr text contains offensive information.</li>
        /// <li>Political.Asr: Detects whether the Asr text (text in the audio) contains inappropriate information.</li>
        /// <li>Political.Ocr: Detects whether the Ocr text contains inappropriate information.</li>
        /// <li>Terrorism.Ocr: Detects whether the Ocr text contains unsafe information.</li>
        /// <li>Prohibited.Asr: Detects prohibited content in the Asr text (text in the audio).</li>
        /// <li>Prohibited.Ocr: Detects prohibited content in the Ocr text.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (frames containing offensive information). This parameter is valid only when the task type is Porn.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PornTask")]
        public AiReviewTaskPornResult PornTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (frames containing unsafe information). This parameter is valid only when the task type is Terrorism.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerrorismTask")]
        public AiReviewTaskTerrorismResult TerrorismTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (frames containing inappropriate information). This parameter is valid only when the task type is Political.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoliticalTask")]
        public AiReviewTaskPoliticalResult PoliticalTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (Asr text containing offensive information). This parameter is valid only when the task type is Porn.Asr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PornAsrTask")]
        public AiReviewTaskPornAsrResult PornAsrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (Ocr text containing offensive information). This parameter is valid only when the task type is Porn.Ocr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PornOcrTask")]
        public AiReviewTaskPornOcrResult PornOcrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (Asr text containing inappropriate information). This parameter is valid only when the task type is Political.Asr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoliticalAsrTask")]
        public AiReviewTaskPoliticalAsrResult PoliticalAsrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (Ocr text containing inappropriate information). This parameter is valid only when the task type is Political.Ocr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PoliticalOcrTask")]
        public AiReviewTaskPoliticalOcrResult PoliticalOcrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task (Ocr text containing unsafe information). This parameter is valid only when the task type is Terrorism.Ocr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerrorismOcrTask")]
        public AiReviewTaskTerrorismOcrResult TerrorismOcrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task for detecting prohibited content in Ocr text. This parameter is valid only when the task type is Prohibited.Ocr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProhibitedOcrTask")]
        public AiReviewTaskProhibitedOcrResult ProhibitedOcrTask{ get; set; }

        /// <summary>
        /// Query result of the video and audio moderation task for detecting prohibited content in Asr text. This parameter is valid only when the task type is Prohibited.Asr.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProhibitedAsrTask")]
        public AiReviewTaskProhibitedAsrResult ProhibitedAsrTask{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamObj(map, prefix + "PornTask.", this.PornTask);
            this.SetParamObj(map, prefix + "TerrorismTask.", this.TerrorismTask);
            this.SetParamObj(map, prefix + "PoliticalTask.", this.PoliticalTask);
            this.SetParamObj(map, prefix + "PornAsrTask.", this.PornAsrTask);
            this.SetParamObj(map, prefix + "PornOcrTask.", this.PornOcrTask);
            this.SetParamObj(map, prefix + "PoliticalAsrTask.", this.PoliticalAsrTask);
            this.SetParamObj(map, prefix + "PoliticalOcrTask.", this.PoliticalOcrTask);
            this.SetParamObj(map, prefix + "TerrorismOcrTask.", this.TerrorismOcrTask);
            this.SetParamObj(map, prefix + "ProhibitedOcrTask.", this.ProhibitedOcrTask);
            this.SetParamObj(map, prefix + "ProhibitedAsrTask.", this.ProhibitedAsrTask);
        }
    }
}

