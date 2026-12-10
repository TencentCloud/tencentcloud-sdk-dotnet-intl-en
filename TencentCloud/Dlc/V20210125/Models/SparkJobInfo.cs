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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class SparkJobInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Spark job ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobId")]
        public string JobId{ get; set; }

        /// <summary>
        /// Spark job name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobName")]
        public string JobName{ get; set; }

        /// <summary>
        /// Spark job type. Valid values: `1` (batch job), `2` (streaming job).
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobType")]
        public long? JobType{ get; set; }

        /// <summary>
        /// Engine name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngine")]
        public string DataEngine{ get; set; }

        /// <summary>
        /// This field has been disused. Use the `Datasource` field instead.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Eni")]
        public string Eni{ get; set; }

        /// <summary>
        /// Whether the program package is uploaded locally. Valid values: `cos`, `lakefs`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocal")]
        public string IsLocal{ get; set; }

        /// <summary>
        /// Program package path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobFile")]
        public string JobFile{ get; set; }

        /// <summary>
        /// Role ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoleArn")]
        public long? RoleArn{ get; set; }

        /// <summary>
        /// Main class of Spark job execution
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainClass")]
        public string MainClass{ get; set; }

        /// <summary>
        /// Command line parameters of the Spark job separated by space
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CmdArgs")]
        public string CmdArgs{ get; set; }

        /// <summary>
        /// Native Spark configurations separated by line break
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobConf")]
        public string JobConf{ get; set; }

        /// <summary>
        /// Whether the dependency JAR packages are uploaded locally. Valid values: `cos`, `lakefs`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocalJars")]
        public string IsLocalJars{ get; set; }

        /// <summary>
        /// Dependency JAR packages of the Spark job separated by comma
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobJars")]
        public string JobJars{ get; set; }

        /// <summary>
        /// Whether the dependency file is uploaded locally. Valid values: `cos`, `lakefs`.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocalFiles")]
        public string IsLocalFiles{ get; set; }

        /// <summary>
        /// Dependency files of the Spark job separated by comma
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobFiles")]
        public string JobFiles{ get; set; }

        /// <summary>
        /// Driver resource size of the Spark job
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobDriverSize")]
        public string JobDriverSize{ get; set; }

        /// <summary>
        /// Executor resource size of the Spark job
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobExecutorSize")]
        public string JobExecutorSize{ get; set; }

        /// <summary>
        /// Number of Spark job executors
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobExecutorNums")]
        public long? JobExecutorNums{ get; set; }

        /// <summary>
        /// Maximum number of retries of the Spark flow task
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobMaxAttempts")]
        public long? JobMaxAttempts{ get; set; }

        /// <summary>
        /// Spark job creator
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobCreator")]
        public string JobCreator{ get; set; }

        /// <summary>
        /// Spark job creation time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobCreateTime")]
        public long? JobCreateTime{ get; set; }

        /// <summary>
        /// Spark job update time
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobUpdateTime")]
        public ulong? JobUpdateTime{ get; set; }

        /// <summary>
        /// Last task ID of the Spark job
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CurrentTaskId")]
        public string CurrentTaskId{ get; set; }

        /// <summary>
        /// Last status of the Spark job
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobStatus")]
        public long? JobStatus{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StreamingStat")]
        public StreamingStatistics StreamingStat{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataSource")]
        public string DataSource{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocalPythonFiles")]
        public string IsLocalPythonFiles{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppPythonFiles")]
        public string AppPythonFiles{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLocalArchives")]
        public string IsLocalArchives{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobArchives")]
        public string JobArchives{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkImage")]
        public string SparkImage{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobPythonFiles")]
        public string JobPythonFiles{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskNum")]
        public long? TaskNum{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineStatus")]
        public long? DataEngineStatus{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("JobExecutorMaxNumbers")]
        public long? JobExecutorMaxNumbers{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SparkImageVersion")]
        public string SparkImageVersion{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SessionId")]
        public string SessionId{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineClusterType")]
        public string DataEngineClusterType{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataEngineImageVersion")]
        public string DataEngineImageVersion{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInherit")]
        public ulong? IsInherit{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSessionStarted")]
        public bool? IsSessionStarted{ get; set; }

        /// <summary>
        /// Note: This field may return null, indicating that no valid values can be obtained.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineTypeDetail")]
        public string EngineTypeDetail{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "JobId", this.JobId);
            this.SetParamSimple(map, prefix + "JobName", this.JobName);
            this.SetParamSimple(map, prefix + "JobType", this.JobType);
            this.SetParamSimple(map, prefix + "DataEngine", this.DataEngine);
            this.SetParamSimple(map, prefix + "Eni", this.Eni);
            this.SetParamSimple(map, prefix + "IsLocal", this.IsLocal);
            this.SetParamSimple(map, prefix + "JobFile", this.JobFile);
            this.SetParamSimple(map, prefix + "RoleArn", this.RoleArn);
            this.SetParamSimple(map, prefix + "MainClass", this.MainClass);
            this.SetParamSimple(map, prefix + "CmdArgs", this.CmdArgs);
            this.SetParamSimple(map, prefix + "JobConf", this.JobConf);
            this.SetParamSimple(map, prefix + "IsLocalJars", this.IsLocalJars);
            this.SetParamSimple(map, prefix + "JobJars", this.JobJars);
            this.SetParamSimple(map, prefix + "IsLocalFiles", this.IsLocalFiles);
            this.SetParamSimple(map, prefix + "JobFiles", this.JobFiles);
            this.SetParamSimple(map, prefix + "JobDriverSize", this.JobDriverSize);
            this.SetParamSimple(map, prefix + "JobExecutorSize", this.JobExecutorSize);
            this.SetParamSimple(map, prefix + "JobExecutorNums", this.JobExecutorNums);
            this.SetParamSimple(map, prefix + "JobMaxAttempts", this.JobMaxAttempts);
            this.SetParamSimple(map, prefix + "JobCreator", this.JobCreator);
            this.SetParamSimple(map, prefix + "JobCreateTime", this.JobCreateTime);
            this.SetParamSimple(map, prefix + "JobUpdateTime", this.JobUpdateTime);
            this.SetParamSimple(map, prefix + "CurrentTaskId", this.CurrentTaskId);
            this.SetParamSimple(map, prefix + "JobStatus", this.JobStatus);
            this.SetParamObj(map, prefix + "StreamingStat.", this.StreamingStat);
            this.SetParamSimple(map, prefix + "DataSource", this.DataSource);
            this.SetParamSimple(map, prefix + "IsLocalPythonFiles", this.IsLocalPythonFiles);
            this.SetParamSimple(map, prefix + "AppPythonFiles", this.AppPythonFiles);
            this.SetParamSimple(map, prefix + "IsLocalArchives", this.IsLocalArchives);
            this.SetParamSimple(map, prefix + "JobArchives", this.JobArchives);
            this.SetParamSimple(map, prefix + "SparkImage", this.SparkImage);
            this.SetParamSimple(map, prefix + "JobPythonFiles", this.JobPythonFiles);
            this.SetParamSimple(map, prefix + "TaskNum", this.TaskNum);
            this.SetParamSimple(map, prefix + "DataEngineStatus", this.DataEngineStatus);
            this.SetParamSimple(map, prefix + "JobExecutorMaxNumbers", this.JobExecutorMaxNumbers);
            this.SetParamSimple(map, prefix + "SparkImageVersion", this.SparkImageVersion);
            this.SetParamSimple(map, prefix + "SessionId", this.SessionId);
            this.SetParamSimple(map, prefix + "DataEngineClusterType", this.DataEngineClusterType);
            this.SetParamSimple(map, prefix + "DataEngineImageVersion", this.DataEngineImageVersion);
            this.SetParamSimple(map, prefix + "IsInherit", this.IsInherit);
            this.SetParamSimple(map, prefix + "IsSessionStarted", this.IsSessionStarted);
            this.SetParamSimple(map, prefix + "EngineTypeDetail", this.EngineTypeDetail);
        }
    }
}

