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

namespace TencentCloud.Wedata.V20210820.Models
{
    using System.Collections.Generic;

    public class EngineTaskInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Engine submission time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineSubmitTime")]
        public string EngineSubmitTime{ get; set; }

        /// <summary>
        /// Engine execution time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineExeTime")]
        public string EngineExeTime{ get; set; }

        /// <summary>
        /// Total execution time of the engine.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineExeTimes")]
        public ulong? EngineExeTimes{ get; set; }

        /// <summary>
        /// cu consumption.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CuConsume")]
        public ulong? CuConsume{ get; set; }

        /// <summary>
        /// Resource consumption.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceUsage")]
        public long? ResourceUsage{ get; set; }

        /// <summary>
        /// Engine name.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineName")]
        public string EngineName{ get; set; }

        /// <summary>
        /// Engine execution status.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineExeStatus")]
        public string EngineExeStatus{ get; set; }

        /// <summary>
        /// Task type.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskKind")]
        public string TaskKind{ get; set; }

        /// <summary>
        /// Task type
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskType")]
        public string TaskType{ get; set; }

        /// <summary>
        /// Task SQL statement.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskContent")]
        public string TaskContent{ get; set; }

        /// <summary>
        /// Total bytes of data scanning.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputBytesSum")]
        public ulong? InputBytesSum{ get; set; }

        /// <summary>
        /// Total shuffle read bytes.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShuffleReadBytesSum")]
        public ulong? ShuffleReadBytesSum{ get; set; }

        /// <summary>
        /// Total number of shuffle read lines.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShuffleReadRecordsSum")]
        public ulong? ShuffleReadRecordsSum{ get; set; }

        /// <summary>
        /// Total number of outputs.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputRecordsSum")]
        public ulong? OutputRecordsSum{ get; set; }

        /// <summary>
        /// Total output in bytes.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// 
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputBytesSum")]
        public ulong? OutputBytesSum{ get; set; }

        /// <summary>
        /// Number of output files.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputFilesNum")]
        public ulong? OutputFilesNum{ get; set; }

        /// <summary>
        /// Number of small files output.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputSmallFilesNum")]
        public ulong? OutputSmallFilesNum{ get; set; }

        /// <summary>
        /// Execution wait time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WaitTime")]
        public ulong? WaitTime{ get; set; }

        /// <summary>
        /// Query result time.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QueryResultTime")]
        public ulong? QueryResultTime{ get; set; }

        /// <summary>
        /// Input parameters.
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdArgs")]
        public string CmdArgs{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EngineSubmitTime", this.EngineSubmitTime);
            this.SetParamSimple(map, prefix + "EngineExeTime", this.EngineExeTime);
            this.SetParamSimple(map, prefix + "EngineExeTimes", this.EngineExeTimes);
            this.SetParamSimple(map, prefix + "CuConsume", this.CuConsume);
            this.SetParamSimple(map, prefix + "ResourceUsage", this.ResourceUsage);
            this.SetParamSimple(map, prefix + "EngineName", this.EngineName);
            this.SetParamSimple(map, prefix + "EngineExeStatus", this.EngineExeStatus);
            this.SetParamSimple(map, prefix + "TaskKind", this.TaskKind);
            this.SetParamSimple(map, prefix + "TaskType", this.TaskType);
            this.SetParamSimple(map, prefix + "TaskContent", this.TaskContent);
            this.SetParamSimple(map, prefix + "InputBytesSum", this.InputBytesSum);
            this.SetParamSimple(map, prefix + "ShuffleReadBytesSum", this.ShuffleReadBytesSum);
            this.SetParamSimple(map, prefix + "ShuffleReadRecordsSum", this.ShuffleReadRecordsSum);
            this.SetParamSimple(map, prefix + "OutputRecordsSum", this.OutputRecordsSum);
            this.SetParamSimple(map, prefix + "OutputBytesSum", this.OutputBytesSum);
            this.SetParamSimple(map, prefix + "OutputFilesNum", this.OutputFilesNum);
            this.SetParamSimple(map, prefix + "OutputSmallFilesNum", this.OutputSmallFilesNum);
            this.SetParamSimple(map, prefix + "WaitTime", this.WaitTime);
            this.SetParamSimple(map, prefix + "QueryResultTime", this.QueryResultTime);
            this.SetParamSimple(map, prefix + "CmdArgs", this.CmdArgs);
        }
    }
}

