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

    public class AiAnalysisTaskReelOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Path of the commentary video.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoPath")]
        public string VideoPath{ get; set; }

        /// <summary>
        /// List of commentated video paths.
        /// 
        /// **Note**:
        /// 1. When a file is returned, `VideoPath` returns a file path, and `VideoPaths` also fills an element with the same path.
        /// 2. When multiple files are returned, `VideoPath` returns an empty string, and `VideoPaths` returns the file path list.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoPaths")]
        public string[] VideoPaths{ get; set; }

        /// <summary>
        /// Script file path.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScriptPath")]
        public string ScriptPath{ get; set; }

        /// <summary>
        /// Storage location of the commentary video.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VideoPath", this.VideoPath);
            this.SetParamArraySimple(map, prefix + "VideoPaths.", this.VideoPaths);
            this.SetParamSimple(map, prefix + "ScriptPath", this.ScriptPath);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
        }
    }
}

