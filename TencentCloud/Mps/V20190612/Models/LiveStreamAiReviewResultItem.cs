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

    public class LiveStreamAiReviewResultItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Type of the review result. Valid values:
        /// <li>ImagePorn: image moderation.</li>
        /// <li>ImageTerrorism: image involving sensitive content.</li>
        /// <li>ImagePolitical: politically sensitive image.</li>
        /// <li>VoicePorn: sound violation.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// Result of porn detection on the image. Valid when Type is ImagePorn.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImagePornResultSet")]
        public LiveStreamAiReviewImagePornResult[] ImagePornResultSet{ get; set; }

        /// <summary>
        /// Image moderation result. Valid when Type is ImageTerrorism.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageTerrorismResultSet")]
        public LiveStreamAiReviewImageTerrorismResult[] ImageTerrorismResultSet{ get; set; }

        /// <summary>
        /// Image moderation result. Valid when Type is ImagePolitical.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImagePoliticalResultSet")]
        public LiveStreamAiReviewImagePoliticalResult[] ImagePoliticalResultSet{ get; set; }

        /// <summary>
        /// Result of sound rule violation. Valid when `Type` is `VoicePorn`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoicePornResultSet")]
        public LiveStreamAiReviewVoicePornResult[] VoicePornResultSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "ImagePornResultSet.", this.ImagePornResultSet);
            this.SetParamArrayObj(map, prefix + "ImageTerrorismResultSet.", this.ImageTerrorismResultSet);
            this.SetParamArrayObj(map, prefix + "ImagePoliticalResultSet.", this.ImagePoliticalResultSet);
            this.SetParamArrayObj(map, prefix + "VoicePornResultSet.", this.VoicePornResultSet);
        }
    }
}

