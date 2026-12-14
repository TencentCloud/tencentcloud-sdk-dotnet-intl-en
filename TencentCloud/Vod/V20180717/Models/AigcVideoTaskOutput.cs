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

    public class AigcVideoTaskOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Output file information of the AIGC video generation task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileInfos")]
        public AigcVideoTaskOutputFileInfo[] FileInfos{ get; set; }

        /// <summary>
        /// <p>Task ID of the task whose type is Procedure. This task is initiated if a task flow template (Procedure) is specified when initiating <a href="https://www.tencentcloud.com/document/product/266/126239?from_cn_redirect=1">Create AIGC Video Generation Task</a>, and the task flow template specifies one or more of MediaProcessTask, AiAnalysisTask, and AiRecognitionTask.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProcedureTaskIds")]
        public string[] ProcedureTaskIds{ get; set; }

        /// <summary>
        /// <p>Duration of the input video, in seconds.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalInputVideoDuration")]
        public ulong? TotalInputVideoDuration{ get; set; }

        /// <summary>
        /// <p>Usage information of the AIGC video generation task.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public AigcVideoTaskUsage Usage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "FileInfos.", this.FileInfos);
            this.SetParamArraySimple(map, prefix + "ProcedureTaskIds.", this.ProcedureTaskIds);
            this.SetParamSimple(map, prefix + "TotalInputVideoDuration", this.TotalInputVideoDuration);
            this.SetParamObj(map, prefix + "Usage.", this.Usage);
        }
    }
}

