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

    public class UserDefineConfigureInfoForUpdate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Control parameter for user-defined character audio/video moderation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FaceReviewInfo")]
        public UserDefineFaceReviewTemplateInfoForUpdate FaceReviewInfo{ get; set; }

        /// <summary>
        /// User-customized voice audio and video review control parameter.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrReviewInfo")]
        public UserDefineAsrTextReviewTemplateInfoForUpdate AsrReviewInfo{ get; set; }

        /// <summary>
        /// User-customized control parameters for text, audio, and video moderation.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OcrReviewInfo")]
        public UserDefineOcrTextReviewTemplateInfoForUpdate OcrReviewInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "FaceReviewInfo.", this.FaceReviewInfo);
            this.SetParamObj(map, prefix + "AsrReviewInfo.", this.AsrReviewInfo);
            this.SetParamObj(map, prefix + "OcrReviewInfo.", this.OcrReviewInfo);
        }
    }
}

