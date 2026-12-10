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

    public class AiAnalysisTaskDubbingOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Dubbed video path.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoPath")]
        public string VideoPath{ get; set; }

        /// <summary>
        /// <p>Tag file path</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerPath")]
        public string SpeakerPath{ get; set; }

        /// <summary>
        /// <p>Voice type id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceId")]
        public string VoiceId{ get; set; }

        /// <summary>
        /// <p>Storage location of the dubbed video.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>Additional results, currently including subtitle file result URLs</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraOutput")]
        public string ExtraOutput{ get; set; }

        /// <summary>
        /// <p>FileId of the dubbed video.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoFileId")]
        public string VideoFileId{ get; set; }

        /// <summary>
        /// <p>FileId of the tag file.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpeakerFileId")]
        public string SpeakerFileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VideoPath", this.VideoPath);
            this.SetParamSimple(map, prefix + "SpeakerPath", this.SpeakerPath);
            this.SetParamSimple(map, prefix + "VoiceId", this.VoiceId);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "ExtraOutput", this.ExtraOutput);
            this.SetParamSimple(map, prefix + "VideoFileId", this.VideoFileId);
            this.SetParamSimple(map, prefix + "SpeakerFileId", this.SpeakerFileId);
        }
    }
}

