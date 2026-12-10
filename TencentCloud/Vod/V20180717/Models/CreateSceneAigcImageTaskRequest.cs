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

    public class CreateSceneAigcImageTaskRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// **VOD application ID. For customers who activate on-demand services after December 25, 2023, when accessing resources in on-demand applications (whether the default application or a newly created application), this field must be filled in with the app ID.**
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// Scenario-based image generation parameter configuration.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneInfo")]
        public AigcImageSceneInfo SceneInfo{ get; set; }

        /// <summary>
        /// Input image list. Supported image formats: jpg, jpeg, png, webp. Different scenarios require different input data:
        /// 
        /// - AI outfit changing scenario: Input Only 1 **model** image.
        /// - AI product image generation scenario: manually input 1–10 images of the same product from different angles.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public SceneAigcImageTaskInputFileInfo[] FileInfos{ get; set; }

        /// <summary>
        /// Configuration of the output media file for a scenario-based image generation task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputConfig")]
        public SceneAigcImageOutputConfig OutputConfig{ get; set; }

        /// <summary>
        /// Identifier for deduplication. If a request with the same identifier has been sent within the past three days, an error is returned for the current request. The maximum length is 50 characters. If this is not specified or left empty, deduplication is not performed.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// Source context. This is used to pass through user request information. The value of this field will be returned in the audio and video quality revival completion callback. The maximum length is 1000 characters.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionContext")]
        public string SessionContext{ get; set; }

        /// <summary>
        /// Task Priority. The higher the value, the higher the priority. The value range is from -10 to 10. If left blank, the default value is 0.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TasksPriority")]
        public long? TasksPriority{ get; set; }

        /// <summary>
        /// Reserved field, used for special purposes.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtInfo")]
        public string ExtInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamObj(map, prefix + "SceneInfo.", this.SceneInfo);
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
            this.SetParamObj(map, prefix + "OutputConfig.", this.OutputConfig);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "SessionContext", this.SessionContext);
            this.SetParamSimple(map, prefix + "TasksPriority", this.TasksPriority);
            this.SetParamSimple(map, prefix + "ExtInfo", this.ExtInfo);
        }
    }
}

