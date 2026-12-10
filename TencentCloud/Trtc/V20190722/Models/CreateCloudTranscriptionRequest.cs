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

namespace TencentCloud.Trtc.V20190722.Models
{
    using System.Collections.Generic;

    public class CreateCloudTranscriptionRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>The <a href="https://www.tencentcloud.com/document/product/647/46351?from_cn_redirect=1#sdkappid">SdkAppId</a> of TRTC is the same as the SdkAppId corresponding to the transcribe room.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// <p>The <a href="https://www.tencentcloud.com/document/product/647/46351?from_cn_redirect=1#roomid">RoomId</a> of TRTC, which is the RoomId corresponding to the transcribed TRTC room. Note: The room ID type defaults to integer. If the room ID type is string, specify it through RoomIdType.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomId")]
        public string RoomId{ get; set; }

        /// <summary>
        /// <p>The room information RoomType must be identical to the data type of the RoomId corresponding to the transcribed room. 0 indicates an integer room number, and 1 indicates a string Room Number.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomIdType")]
        public ulong? RoomIdType{ get; set; }

        /// <summary>
        /// <p>Parameters for the transcribe service to join TRTC room.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranscriptionParam")]
        public TranscriptionParam TranscriptionParam{ get; set; }

        /// <summary>
        /// <p>Parameters used by the ASR transcribe service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AsrParam")]
        public AsrParam AsrParam{ get; set; }

        /// <summary>
        /// <p>Parameters used to transcribe the translation service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslationParam")]
        public TranslationParam TranslationParam{ get; set; }

        /// <summary>
        /// <p>Parameters used by the TTS transcribe service.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTSParam")]
        public TTSParam[] TTSParam{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "RoomId", this.RoomId);
            this.SetParamSimple(map, prefix + "RoomIdType", this.RoomIdType);
            this.SetParamObj(map, prefix + "TranscriptionParam.", this.TranscriptionParam);
            this.SetParamObj(map, prefix + "AsrParam.", this.AsrParam);
            this.SetParamObj(map, prefix + "TranslationParam.", this.TranslationParam);
            this.SetParamArrayObj(map, prefix + "TTSParam.", this.TTSParam);
        }
    }
}

