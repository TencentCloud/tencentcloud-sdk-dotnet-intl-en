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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class TaskRetryStrategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// Maximum number of retries. Default value: 3.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxRetryTimes")]
        public long? MaxRetryTimes{ get; set; }

        /// <summary>
        /// Waiting time between retries. Default value: 5.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryBetweenWaitTime")]
        public long? RetryBetweenWaitTime{ get; set; }

        /// <summary>
        /// Unit of the waiting time between retries
        /// Milliseconds: MILLISECOND. Seconds: SECOND. Minutes (default): MINUTE. Hours: HOUR.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RetryBetweenWaitTimeUnit")]
        public string RetryBetweenWaitTimeUnit{ get; set; }

        /// <summary>
        /// Retry switch when a task fails. Default value: true.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRunFailureRetrySwitch")]
        public bool? TaskRunFailureRetrySwitch{ get; set; }

        /// <summary>
        /// Retry switch when a task times out. Default value: false.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TaskRunTimeoutRetrySwitch")]
        public bool? TaskRunTimeoutRetrySwitch{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MaxRetryTimes", this.MaxRetryTimes);
            this.SetParamSimple(map, prefix + "RetryBetweenWaitTime", this.RetryBetweenWaitTime);
            this.SetParamSimple(map, prefix + "RetryBetweenWaitTimeUnit", this.RetryBetweenWaitTimeUnit);
            this.SetParamSimple(map, prefix + "TaskRunFailureRetrySwitch", this.TaskRunFailureRetrySwitch);
            this.SetParamSimple(map, prefix + "TaskRunTimeoutRetrySwitch", this.TaskRunTimeoutRetrySwitch);
        }
    }
}

