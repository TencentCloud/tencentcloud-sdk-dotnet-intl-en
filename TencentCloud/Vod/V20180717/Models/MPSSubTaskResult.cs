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

    public class MPSSubTaskResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Task type. The specific subtask type in the WorkflowTask structure of MPS. Value:
        /// <li>MediaProcess.Transcode: audio and video transcoding task.</li>
        /// <li>AiAnalysis.DeLogo: intelligent erasure task.</li>
        /// <li>AiAnalysis.ClassificationTask: intelligent classification task.</li>
        /// <li>AiAnalysis.CoverTask: Intelligent Cover Task.</li>
        /// <li>AiAnalysis.TagTask: intelligent tag task.</li>
        /// <li>AiAnalysis.FrameTagTask: intelligent frame-specific tagging task.</li>
        /// <li>AiAnalysis.HighlightTask: intelligent highlight task.</li>
        /// <li>AiAnalysis.SegmentTask: intelligent video splitting task.</li>
        /// <li>AiAnalysis.HeadTailTask: intelligent opening and closing credits task.</li>
        /// <li>AiAnalysis.DescriptionTask: intelligent summarization task.</li>
        /// <li>AiAnalysis.HorizontalToVerticalTask: Intelligent Landscape to Portrait Task.</li>
        /// <li>AiAnalysis.DubbingTask: intelligent dubbing task.</li>
        /// <li>AiAnalysis.VideoRemakeTask: intelligent deduplication task.</li>
        /// <li>AiAnalysis.VideoComprehensionTask: video understanding task.</li>
        /// <li>SmartSubtitle.AsrFullTextTask: intelligent speech full-text recognition task.</li>
        /// <li>SmartSubtitle.TransTextTask: Translation result.</li>
        /// <li>SmartSubtitle.PureSubtitleTransTask: returns the translation result of a pure subtitle file.</li>
        /// <li>SmartSubtitle.OcrFullTextTask: intelligent text extraction subtitle task.</li>
        /// <li>SmartErase: intelligent erasure task.</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// Task status. It has three values: PROCESSING, SUCCESS, and FAIL.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// Error code. `0` indicates success. Other values indicate failure.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErrCode")]
        public string ErrCode{ get; set; }

        /// <summary>
        /// Error message.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// Input of the MPS video processing task. This field corresponds to the Input result returned by the MPS task, returned in JSON format.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Input")]
        public string Input{ get; set; }

        /// <summary>
        /// Output of the MPS video processing task.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Output")]
        public MPSTaskOutput Output{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ErrCode", this.ErrCode);
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamSimple(map, prefix + "Input", this.Input);
            this.SetParamObj(map, prefix + "Output.", this.Output);
        }
    }
}

