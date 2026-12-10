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

namespace TencentCloud.Tiw.V20190919.Models
{
    using System.Collections.Generic;

    public class TranscodeTaskSearchResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Creation time of the task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// Unique task ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// Current task status.
        /// - QUEUED: Queuing for transcoding.
        /// - PROCESSING: Transcoding in progress.
        /// - FINISHED: Transcoding finished.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Original name of the transcoded document.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginalFilename")]
        public string OriginalFilename{ get; set; }

        /// <summary>
        /// SdkAppId of the whiteboard application.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public long? SdkAppId{ get; set; }

        /// <summary>
        /// Transcoding task result.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Result")]
        public TranscodeTaskResult Result{ get; set; }

        /// <summary>
        /// Specifies whether the transcoding is static.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsStatic")]
        public bool? IsStatic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "OriginalFilename", this.OriginalFilename);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamObj(map, prefix + "Result.", this.Result);
            this.SetParamSimple(map, prefix + "IsStatic", this.IsStatic);
        }
    }
}

