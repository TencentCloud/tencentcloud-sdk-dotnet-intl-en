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

    public class DescribeInstanceLogDetailRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>Project ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProjectId")]
        public string ProjectId{ get; set; }

        /// <summary>
        /// <p>Task ID.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskId")]
        public string TaskId{ get; set; }

        /// <summary>
        /// <p>Data time</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurRunDate")]
        public string CurRunDate{ get; set; }

        /// <summary>
        /// <p>Log level. Valid values: Info/Debug/Warn/Error/All</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogLevelType")]
        public string LogLevelType{ get; set; }

        /// <summary>
        /// <p>File type. Valid values: Log/Code</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionFileType")]
        public string ExecutionFileType{ get; set; }

        /// <summary>
        /// <p>Execution id of the unified execution platform. Note: Either ExecutionJobId or "BrokerIp+OriginFileName" must be non-empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecutionJobId")]
        public string ExecutionJobId{ get; set; }

        /// <summary>
        /// <p>Server Ip. Note: Either "BrokerIp+OriginFileName" or ExecutionJobId must be non-empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BrokerIp")]
        public string BrokerIp{ get; set; }

        /// <summary>
        /// <p>File Name. Note: Either &quot;BrokerIp+OriginFileName&quot; or ExecutionJobId must be non-empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginFileName")]
        public string OriginFileName{ get; set; }

        /// <summary>
        /// <p>Start line</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartCount")]
        public long? StartCount{ get; set; }

        /// <summary>
        /// <p>Number of lines per query</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineCount")]
        public long? LineCount{ get; set; }

        /// <summary>
        /// <p>Extended log query information. It is required when querying logs by page through the unified execution platform API, and is null for the first page.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtInfo")]
        public string ExtInfo{ get; set; }

        /// <summary>
        /// Request source. Valid values: WEB (frontend) and CLIENT (client).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestFromSource")]
        public string RequestFromSource{ get; set; }

        /// <summary>
        /// <p>Matches logs based on lifecycle basic data.Note: Required when Dynamic is true.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceLifeDetailDtoList")]
        public InstanceLifeDetailDto[] InstanceLifeDetailDtoList{ get; set; }

        /// <summary>
        /// <p>Current lifecycle</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentLifeRound")]
        public long? CurrentLifeRound{ get; set; }

        /// <summary>
        /// <p>Total number of lifecycles</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLifeRound")]
        public long? MaxLifeRound{ get; set; }

        /// <summary>
        /// <p>Number of retries for the current lifecycle</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tries")]
        public long? Tries{ get; set; }

        /// <summary>
        /// <p>Dynamically load logs; When Dynamic is true, InstanceLifeDetailDtoList must be passed and cannot be empty.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Dynamic")]
        public bool? Dynamic{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ProjectId", this.ProjectId);
            this.SetParamSimple(map, prefix + "TaskId", this.TaskId);
            this.SetParamSimple(map, prefix + "CurRunDate", this.CurRunDate);
            this.SetParamSimple(map, prefix + "LogLevelType", this.LogLevelType);
            this.SetParamSimple(map, prefix + "ExecutionFileType", this.ExecutionFileType);
            this.SetParamSimple(map, prefix + "ExecutionJobId", this.ExecutionJobId);
            this.SetParamSimple(map, prefix + "BrokerIp", this.BrokerIp);
            this.SetParamSimple(map, prefix + "OriginFileName", this.OriginFileName);
            this.SetParamSimple(map, prefix + "StartCount", this.StartCount);
            this.SetParamSimple(map, prefix + "LineCount", this.LineCount);
            this.SetParamSimple(map, prefix + "ExtInfo", this.ExtInfo);
            this.SetParamSimple(map, prefix + "RequestFromSource", this.RequestFromSource);
            this.SetParamArrayObj(map, prefix + "InstanceLifeDetailDtoList.", this.InstanceLifeDetailDtoList);
            this.SetParamSimple(map, prefix + "CurrentLifeRound", this.CurrentLifeRound);
            this.SetParamSimple(map, prefix + "MaxLifeRound", this.MaxLifeRound);
            this.SetParamSimple(map, prefix + "Tries", this.Tries);
            this.SetParamSimple(map, prefix + "Dynamic", this.Dynamic);
        }
    }
}

