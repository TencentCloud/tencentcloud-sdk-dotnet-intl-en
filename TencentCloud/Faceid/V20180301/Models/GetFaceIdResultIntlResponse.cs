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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class GetFaceIdResultIntlResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// The return code of the verification result.
        /// 0: Success.
        /// 1001: Failed to call the liveness engine.
        /// 1002: Suspected spoofed recording.
        /// 1004: Face detection failed.
        /// 1005: Liveness detection failed.
        /// 1201: Lighting is too dark or overexposed.
        /// 2004: The image passed in is too large or too small.
        /// 2012: Multiple faces detected.
        /// 2013: No face was detected, or the face detected was incomplete.
        /// 2014: The image resolution is too low or the quality does not meet the requirements.
        /// 2015: Face comparison failed.
        /// 2016: The similarity did not reach the standard passing threshold.
        /// 2017: Facial occlusion detected.
        /// -999: The verification process wasn't finished.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public string Result{ get; set; }

        /// <summary>
        /// The description of the verification result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// The best frame screenshot (in Base64) obtained during the verification.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BestFrame")]
        public string BestFrame{ get; set; }

        /// <summary>
        /// The video file (Base64) for verification.Used for verification, contains specific color reflection effects.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Video")]
        public string Video{ get; set; }

        /// <summary>
        /// Records the specific action performed by the user, used for AI Face Shield analysis.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActionVideo")]
        public string ActionVideo{ get; set; }

        /// <summary>
        /// The similarity, with a value range of 0-100. A greater value indicates higher similarity. This parameter is returned only in the `compare` (selfie verification) mode.
        /// Note: The Similarity metric is exclusively valid for "compare" mode. In "liveness" mode, the returned Similarity value (0.0) is non-significant and should be ignored.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Similarity")]
        public float? Similarity{ get; set; }

        /// <summary>
        /// The pass-through parameter.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extra")]
        public string Extra{ get; set; }

        /// <summary>
        /// Describe the risk level of the device where the current request is located, with a total of 4 levels. The details are as follows:
        /// 1 - Secure
        /// 2 - Low Risk
        /// 3 - Medium Risk
        /// 4 - High Risk
        /// Empty - Risk level not obtained.
        /// Only returned for the Enhance and Plus version, with the default value being empty.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceInfoLevel")]
        public string DeviceInfoLevel{ get; set; }

        /// <summary>
        /// Describes the detailed reason for the current liveness detection failure. Output only when SdkVersion is PLUS or PRO. Details are as follows:
        /// 01 - User kept eyes closed throughout the process.
        /// 02 - User failed to complete the specified action.
        /// 03 - Suspected photo replay attack.
        /// 04 - Suspected synthetic image.
        /// 05 - Suspected synthetic video.
        /// 06 - Suspected synthetic action.
        /// 07 - Suspected fraud template.
        /// 08 - Suspected watermark existence.
        /// 09 - Light verification failed.
        /// 10 - Face verification failed.
        /// 11 - Poor face quality.
        /// 12 - Unqualified collection quality.
        /// 13 - Suspected adversarial sample attack.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LivenessInfoTag")]
        public string[] LivenessInfoTag{ get; set; }

        /// <summary>
        /// The unique request ID, generated by the server, will be returned for every request (if the request fails to reach the server for other reasons, the request will not obtain a RequestId). RequestId is required for locating a problem.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Result", this.Result);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "BestFrame", this.BestFrame);
            this.SetParamSimple(map, prefix + "Video", this.Video);
            this.SetParamSimple(map, prefix + "ActionVideo", this.ActionVideo);
            this.SetParamSimple(map, prefix + "Similarity", this.Similarity);
            this.SetParamSimple(map, prefix + "Extra", this.Extra);
            this.SetParamSimple(map, prefix + "DeviceInfoLevel", this.DeviceInfoLevel);
            this.SetParamArraySimple(map, prefix + "LivenessInfoTag.", this.LivenessInfoTag);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

